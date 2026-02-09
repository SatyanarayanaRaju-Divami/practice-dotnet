# Technical Specification: Production Logger Service

**Project:** Capstone-dotnet  
**Component:** Centralized Logging Infrastructure  
**Version:** 1.0.0  
**Last Updated:** February 9, 2026  
**Owner:** Backend Engineering Team  

---

## Table of Contents

1. [Overview](#1-overview)
2. [Architecture](#2-architecture)
3. [Component Specifications](#3-component-specifications)
4. [API Interface](#4-api-interface)
5. [Configuration Specification](#5-configuration-specification)
6. [Integration Guide](#6-integration-guide)
7. [Security Requirements](#7-security-requirements)
8. [Performance Requirements](#8-performance-requirements)
9. [Error Handling](#9-error-handling)
10. [Testing Requirements](#10-testing-requirements)
11. [Dependencies](#11-dependencies)
12. [Deployment Considerations](#12-deployment-considerations)

---

## 1. Overview

### 1.1 Purpose
Provide a centralized, production-ready logging infrastructure for the Capstone-dotnet ASP.NET Core Web API with structured logging, distributed tracing, and cloud telemetry integration.

### 1.2 Goals
- **Standardization**: Enforce consistent logging patterns across all application layers
- **Observability**: Enable distributed tracing through correlation IDs
- **Security**: Prevent sensitive data leakage in logs
- **Reliability**: Non-blocking, failure-resistant logging
- **Cloud Integration**: Seamless Azure Application Insights telemetry

### 1.3 Non-Goals
- Log aggregation and storage (handled by Serilog sinks)
- Real-time log analytics (handled by Application Insights)
- Log rotation and retention policies (infrastructure concern)

### 1.4 Success Metrics
- Zero application crashes due to logging failures
- 100% correlation ID coverage for HTTP requests
- < 5ms logging overhead per operation
- Zero sensitive data in production logs

---

## 2. Architecture

### 2.1 Architectural Principles

```
┌─────────────────────────────────────────────────────────────┐
│                     Application Layer                       │
│  (Controllers, Services, Repositories)                      │
│                          ↓                                   │
│            Depends on ILoggerService ONLY                   │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                    LoggerService (Wrapper)                   │
│  - Enforces structured logging                              │
│  - Injects correlation IDs                                  │
│  - Filters sensitive data                                   │
│  - Wraps Microsoft.Extensions.Logging.ILogger               │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│               Microsoft.Extensions.Logging                   │
│                   (Abstraction Layer)                        │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                    Serilog (Provider)                        │
│  - Log enrichment (environment, thread, context)            │
│  - Formatting and serialization                             │
│  - Async buffering                                          │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                        Sinks Layer                           │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │   Console    │  │ App Insights │  │    File      │      │
│  │  (Dev Only)  │  │ (Production) │  │  (Optional)  │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
```

### 2.2 Middleware Pipeline

```
HTTP Request
     ↓
[CorrelationIdMiddleware] ← Extracts/generates correlation ID
     ↓
[Serilog Request Logging] ← Logs HTTP request/response
     ↓
[Authentication]
     ↓
[Authorization]
     ↓
[Controllers] ← Uses ILoggerService
     ↓
[Services] ← Uses ILoggerService
     ↓
[Repositories] ← Uses ILoggerService
     ↓
HTTP Response (with X-Correlation-Id header)
```

### 2.3 Data Flow

```
1. Request arrives with/without X-Correlation-Id header
2. CorrelationIdMiddleware:
   - Reads header OR generates GUID
   - Stores in HttpContext.Items["CorrelationId"]
   - Pushes to Serilog LogContext
   - Adds to response headers
3. LoggerService.LogInformation():
   - Retrieves correlation ID from HttpContext
   - Sanitizes properties (removes sensitive fields)
   - Formats structured log message
   - Calls ILogger<T> with enriched data
4. Serilog:
   - Enriches with environment/thread metadata
   - Serializes to JSON
   - Sends to sinks asynchronously
5. Sinks:
   - Console: Immediate output (dev)
   - Application Insights: Batched telemetry (prod)
```

---

## 3. Component Specifications

### 3.1 ILoggerService Interface

**File:** `Logging/ILoggerService.cs`

**Purpose:** Define the contract for standardized logging across the application.

**Methods:**

| Method | Parameters | Return | Description |
|--------|-----------|--------|-------------|
| `LogInformation` | `string message, object? properties = null` | `void` | Logs informational events (normal operations) |
| `LogWarning` | `string message, object? properties = null` | `void` | Logs non-critical issues (degraded state) |
| `LogError` | `Exception ex, string message, object? properties = null` | `void` | Logs recoverable errors with exception details |
| `LogCritical` | `Exception ex, string message, object? properties = null` | `void` | Logs system-level failures requiring immediate attention |

**Design Decisions:**
- No async methods: Logging is fire-and-forget via async sinks
- No `LogDebug`/`LogTrace`: Use standard `ILogger<T>` for verbose debugging
- Mandatory exception for Error/Critical: Enforces proper error context
- Optional properties: Enables structured logging without forcing it

---

### 3.2 LoggerService Implementation

**File:** `Logging/LoggerService.cs`

**Dependencies:**
- `ILogger<LoggerService>`: ASP.NET Core logging abstraction
- `IHttpContextAccessor`: Access to current HTTP request context

**Key Methods:**

#### 3.2.1 GetCorrelationId()
```csharp
private string GetCorrelationId()
```
**Behavior:**
- Reads `HttpContext.Items["CorrelationId"]`
- Returns correlation ID string or `"NO-CORRELATION-ID"` if not found
- Non-throwing: Always returns a valid string

**Edge Cases:**
- No HTTP context (background jobs): Returns `"NO-CORRELATION-ID"`
- Null HttpContext: Returns `"NO-CORRELATION-ID"`

---

#### 3.2.2 GetPropertyValues()
```csharp
private Dictionary<string, object?> GetPropertyValues(object properties)
```
**Behavior:**
- Reflects over anonymous object properties
- Calls `IsSensitiveProperty()` for each property
- Replaces sensitive values with `"***REDACTED***"`
- Returns sanitized dictionary

**Performance:**
- Cached reflection: Consider implementing property cache for high-throughput scenarios
- O(n) complexity where n = number of properties

---

#### 3.2.3 IsSensitiveProperty()
```csharp
private bool IsSensitiveProperty(string propertyName)
```
**Behavior:**
- Case-insensitive substring matching
- Checks against hardcoded sensitive field list

**Sensitive Fields (Configurable):**
- password / passwordhash
- token
- secret
- apikey
- authorization
- creditcard
- ssn
- auth

**Extensibility:** Can be moved to configuration file for runtime updates.

---

### 3.3 CorrelationIdMiddleware

**File:** `Logging/CorrelationIdMiddleware.cs`

**Purpose:** Inject correlation IDs into every HTTP request for distributed tracing.

**Configuration:**
```csharp
public static class CorrelationIdMiddlewareExtensions
{
    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder builder)
}
```

**Behavior:**
1. Read `X-Correlation-Id` from request headers
2. If missing or whitespace, generate new GUID
3. Store in `HttpContext.Items["CorrelationId"]`
4. Push to `Serilog.LogContext` using `LogContext.PushProperty()`
5. Add `X-Correlation-Id` to response headers
6. Invoke next middleware in pipeline

**Header Handling:**
- **Request Header:** `X-Correlation-Id` (read)
- **Response Header:** `X-Correlation-Id` (write, using indexer to avoid duplicates)

**Thread Safety:** 
- Scoped to single HTTP request
- LogContext uses AsyncLocal for thread-safe context propagation

---

## 4. API Interface

### 4.1 ILoggerService Methods

#### LogInformation
```csharp
void LogInformation(string message, object? properties = null)
```

**Purpose:** Log successful operations, milestones, and normal events.

**Parameters:**
- `message`: Template string (NOT interpolated). Use placeholders like "User {Email} registered"
- `properties`: Anonymous object with structured data

**Example Usage:**
```csharp
_logger.LogInformation("User registration started", new { Email = dto.Email, UserType = "User" });
```

**Output Example:**
```
[2026-02-09 14:23:45.123 INF] [abc-123-xyz] User registration started {"Email":"user@example.com","UserType":"User"}
```

---

#### LogWarning
```csharp
void LogWarning(string message, object? properties = null)
```

**Purpose:** Log degraded state, missing resources, retries, or non-critical issues.

**Use Cases:**
- User not found (404 scenarios)
- Rate limiting triggered
- Cache miss
- Validation failures

**Example Usage:**
```csharp
_logger.LogWarning("Policy not found", new { PolicyId = 123 });
```

---

#### LogError
```csharp
void LogError(Exception ex, string message, object? properties = null)
```

**Purpose:** Log recoverable errors that are caught and handled.

**Parameters:**
- `ex`: Exception object with stack trace
- `message`: Contextual description
- `properties`: Additional context

**Use Cases:**
- Database constraint violations
- External API failures (with retry)
- Business rule violations
- Validation errors

**Example Usage:**
```csharp
try
{
    await _repository.SaveAsync(entity);
}
catch (DbUpdateException ex)
{
    _logger.LogError(ex, "Failed to save entity", new { EntityId = entity.Id });
    throw;
}
```

---

#### LogCritical
```csharp
void LogCritical(Exception ex, string message, object? properties = null)
```

**Purpose:** Log system-level failures requiring immediate human intervention.

**Use Cases:**
- Database connection failures
- Payment gateway down
- Configuration missing
- Unhandled exceptions in critical paths

**Example Usage:**
```csharp
_logger.LogCritical(ex, "Database connection pool exhausted", new { ConnectionString = "redacted" });
```

**Alert Integration:** Should trigger PagerDuty/on-call alerts in production.

---

## 5. Configuration Specification

### 5.1 appsettings.json (Development)

```json
{
  "Serilog": {
    "Using": [ "Serilog.Sinks.Console", "Serilog.Sinks.Async" ],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Async",
        "Args": {
          "configure": [
            {
              "Name": "Console",
              "Args": {
                "theme": "Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme::Code, Serilog.Sinks.Console",
                "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"
              }
            }
          ]
        }
      }
    ],
    "Enrich": [ "FromLogContext", "WithThreadId", "WithEnvironmentName" ],
    "Properties": {
      "Application": "Capstone-dotnet"
    }
  }
}
```

**Key Settings:**
- `MinimumLevel.Default`: Lowest severity to log (Debug < Information < Warning < Error < Fatal)
- `MinimumLevel.Override`: Namespace-specific overrides to reduce framework noise
- `WriteTo.Async`: Non-blocking sink wrapper
- `Enrich`: Automatic metadata enrichment
- `Properties`: Static properties added to all logs

---

### 5.2 appsettings.Production.json

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    },
    "WriteTo": [
      {
        "Name": "Async",
        "Args": {
          "configure": [
            {
              "Name": "ApplicationInsights",
              "Args": {
                "connectionString": "${APPINSIGHTS_CONNECTION_STRING}",
                "telemetryConverter": "Serilog.Sinks.ApplicationInsights.TelemetryConverters.TraceTelemetryConverter, Serilog.Sinks.ApplicationInsights"
              }
            },
            {
              "Name": "Console",
              "Args": {
                "restrictedToMinimumLevel": "Warning"
              }
            }
          ]
        }
      }
    ]
  }
}
```

**Production Differences:**
- Application Insights sink enabled
- Console sink restricted to Warning+ only
- Connection string from environment variable
- Higher minimum levels to reduce noise

---

### 5.3 Program.cs Configuration

```csharp
// Bootstrap logger for startup errors
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "Capstone-dotnet")
    .Enrich.WithEnvironmentName()
    .WriteTo.Console()
    .CreateBootstrapLogger();

// Full logger from configuration
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "Capstone-dotnet")
    .Enrich.WithEnvironmentName());
```

**Bootstrap Logger:** Captures startup errors before configuration is loaded.

---

### 5.4 Dependency Injection Registration

```csharp
// Required services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ILoggerService, LoggerService>();

// Middleware registration (order matters)
app.UseCorrelationId();           // FIRST: Inject correlation ID
app.UseSerilogRequestLogging();   // SECOND: Log HTTP requests
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

---

## 6. Integration Guide

### 6.1 Controller Integration

```csharp
[ApiController]
[Route("api/[controller]")]
public class SampleController : ControllerBase
{
    private readonly ISampleService _service;
    private readonly ILoggerService _logger;

    public SampleController(ISampleService service, ILoggerService logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SampleDto dto)
    {
        _logger.LogInformation("Create operation started", new { EntityType = "Sample" });
        
        try
        {
            var result = await _service.CreateAsync(dto);
            
            _logger.LogInformation("Create operation successful", new { 
                EntityId = result.Id 
            });
            
            return Ok(result);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation failed", new { Errors = ex.Errors });
            return BadRequest(ex.Errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create operation failed", new { 
                EntityType = "Sample" 
            });
            return StatusCode(500, "Internal server error");
        }
    }
}
```

---

### 6.2 Service Layer Integration

```csharp
public class SampleService : ISampleService
{
    private readonly ISampleRepository _repository;
    private readonly ILoggerService _logger;

    public SampleService(ISampleRepository repository, ILoggerService logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Sample> CreateAsync(SampleDto dto)
    {
        _logger.LogInformation("Creating entity in service layer", new { 
            EntityType = "Sample" 
        });

        var entity = MapToEntity(dto);
        
        try
        {
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            
            _logger.LogInformation("Entity persisted successfully", new { 
                EntityId = entity.Id 
            });
            
            return entity;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error during entity creation", new { 
                EntityType = "Sample" 
            });
            throw;
        }
    }
}
```

---

### 6.3 Repository Layer Integration

```csharp
public class SampleRepository : ISampleRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILoggerService _logger;

    public SampleRepository(ApplicationDbContext context, ILoggerService logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Sample?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Querying database", new { 
            EntityType = "Sample", 
            EntityId = id 
        });

        var result = await _context.Samples.FindAsync(id);
        
        if (result == null)
        {
            _logger.LogWarning("Entity not found", new { 
                EntityType = "Sample", 
                EntityId = id 
            });
        }
        
        return result;
    }
}
```

---

## 7. Security Requirements

### 7.1 Sensitive Data Protection

**Requirement:** No sensitive data in logs (production or development).

**Automated Redaction:**
The `LoggerService.IsSensitiveProperty()` method automatically redacts:

| Field Pattern | Example | Redacted Output |
|--------------|---------|-----------------|
| password | `Password`, `password`, `PasswordHash` | `***REDACTED***` |
| token | `Token`, `AccessToken`, `RefreshToken` | `***REDACTED***` |
| secret | `Secret`, `ClientSecret` | `***REDACTED***` |
| apikey | `ApiKey`, `API_KEY` | `***REDACTED***` |
| authorization | `Authorization` | `***REDACTED***` |
| creditcard | `CreditCard`, `CardNumber` | `***REDACTED***` |
| ssn | `SSN`, `SocialSecurityNumber` | `***REDACTED***` |
| auth | `Auth`, `AuthCode` | `***REDACTED***` |

**Example:**
```csharp
_logger.LogInformation("User data", new { 
    Email = "user@example.com",      // ✅ Logged
    Password = "secret123"            // ❌ Logged as "***REDACTED***"
});
```

---

### 7.2 PII Handling

**Requirement:** Personal Identifiable Information must be logged carefully.

**Guidelines:**
- ✅ **Safe to log:** UserID, Email (for troubleshooting)
- ⚠️ **Contextual:** IP addresses (only if required for security)
- ❌ **Never log:** Full names in production, phone numbers, addresses

**Example:**
```csharp
// ✅ GOOD
_logger.LogInformation("User login", new { UserId = 123, Email = "user@example.com" });

// ❌ BAD
_logger.LogInformation("User login", new { 
    FullName = "John Doe", 
    Phone = "+1234567890",
    Address = "123 Main St"
});
```

---

### 7.3 Exception Handling

**Requirement:** Stack traces in logs must not expose sensitive internal paths or secrets.

**Compliance:**
- Serilog automatically sanitizes stack traces
- Do NOT log exception messages that contain sensitive data
- Use structured properties instead of string interpolation

---

## 8. Performance Requirements

### 8.1 Latency Requirements

| Metric | Target | Measurement |
|--------|--------|-------------|
| Logging overhead per operation | < 5ms | P95 |
| Correlation ID retrieval | < 1ms | P99 |
| Property sanitization | < 2ms | P95 |
| Async sink buffering | Non-blocking | Always |

---

### 8.2 Throughput Requirements

| Scenario | Requirement |
|----------|-------------|
| Logs per second (per instance) | > 1000 |
| Concurrent requests | 500+ without degradation |
| Memory overhead | < 50MB for log buffers |

---

### 8.3 Optimization Strategies

1. **Async Sinks:** All sinks wrapped in `Serilog.Sinks.Async`
2. **Lazy Evaluation:** Properties only serialized if log level is enabled
3. **Buffering:** Application Insights batches telemetry
4. **Sampling:** Consider sampling in high-volume scenarios (future)

---

## 9. Error Handling

### 9.1 Logging Failure Handling

**Requirement:** Logging failures must never crash the application.

**Implementation:**
```csharp
public void LogInformation(string message, object? properties = null)
{
    try
    {
        // Logging logic
    }
    catch (Exception ex)
    {
        // Fallback: Log to ILogger directly
        _logger.LogWarning(ex, "Failed to log information message");
    }
}
```

**Guarantees:**
- No exceptions propagated to caller
- Fallback logging to underlying ILogger
- Degraded logging better than no logging

---

### 9.2 Sink Failure Handling

**Behavior:**
- Serilog internally handles sink failures
- Failed writes to Application Insights are retried
- Console sink failures are ignored (rare)

**Configuration:**
```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "Async",
        "Args": {
          "bufferSize": 10000,
          "blockWhenFull": false  // Drop logs instead of blocking
        }
      }
    ]
  }
}
```

---

## 10. Testing Requirements

### 10.1 Unit Tests

**Required Tests:**

1. **Correlation ID Injection:**
   - Middleware generates GUID when header missing
   - Middleware reads existing correlation ID from header
   - Correlation ID added to response headers

2. **Sensitive Data Redaction:**
   - Password fields redacted
   - Token fields redacted
   - Email addresses NOT redacted

3. **Property Serialization:**
   - Anonymous objects serialized correctly
   - Null properties handled gracefully
   - Nested objects supported

---

### 10.2 Integration Tests

**Required Tests:**

1. **End-to-End Logging:**
   - HTTP request → Controller → Service → Repository
   - All logs contain same correlation ID
   - Logs appear in configured sinks

2. **Log Levels:**
   - Information logs for successful operations
   - Warning logs for validation failures
   - Error logs for exceptions
   - Critical logs for system failures

---

### 10.3 Performance Tests

**Required Tests:**

1. **Load Testing:**
   - 1000 requests/second with logging enabled
   - Measure p95/p99 latency impact
   - Memory profiling

2. **Stress Testing:**
   - Logging failures don't crash application
   - Buffer overflow handled gracefully

---

## 11. Dependencies

### 11.1 NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| `Serilog.AspNetCore` | 10.0.0 | Core Serilog integration |
| `Serilog.Sinks.ApplicationInsights` | 5.0.0 | Azure telemetry |
| `Serilog.Sinks.Async` | 2.1.0 | Non-blocking sinks |
| `Serilog.Enrichers.Environment` | 3.0.1 | Environment metadata |
| `Serilog.Enrichers.Thread` | 4.0.0 | Thread metadata |

---

### 11.2 Framework Dependencies

| Dependency | Minimum Version |
|------------|-----------------|
| .NET | 6.0 |
| ASP.NET Core | 6.0 |
| Microsoft.Extensions.Logging | 6.0 |

---

## 12. Deployment Considerations

### 12.1 Environment Variables

| Variable | Purpose | Required |
|----------|---------|----------|
| `ASPNETCORE_ENVIRONMENT` | Determines which appsettings file to load | Yes |
| `APPINSIGHTS_CONNECTION_STRING` | Azure Application Insights connection | Production only |

**Example:**
```bash
export ASPNETCORE_ENVIRONMENT=Production
export APPINSIGHTS_CONNECTION_STRING="InstrumentationKey=xxx;IngestionEndpoint=https://..."
```

---

### 12.2 Azure Application Insights Setup

1. Create Application Insights resource in Azure Portal
2. Copy connection string from resource
3. Set environment variable or update `appsettings.Production.json`
4. Deploy application
5. Verify telemetry in Azure Portal (5-10 min delay)

---

### 12.3 Monitoring and Alerts

**Recommended Alerts (Azure Monitor):**

| Alert | Condition | Action |
|-------|-----------|--------|
| Critical logs | Count > 1 in 5 minutes | Page on-call engineer |
| Error spike | Count > 50 in 5 minutes | Notify team channel |
| No telemetry | No data for 10 minutes | Check application health |

---

## 13. Appendix

### 13.1 Log Level Guidelines

| Level | When to Use | Examples |
|-------|-------------|----------|
| **Information** | Normal operations | User login, data created, job completed |
| **Warning** | Degraded state | Cache miss, retry attempt, validation failure |
| **Error** | Recoverable error | DB constraint violation, API timeout, business rule violation |
| **Critical** | System failure | DB connection failure, payment gateway down, config missing |

---

### 13.2 Correlation ID Format

**Format:** GUID (36 characters)  
**Example:** `abc12345-def6-7890-1234-567890abcdef`

**Client-Provided:** Can be any string (max 100 characters)  
**Server-Generated:** Always GUID v4

---

### 13.3 Breaking Changes

This is version 1.0.0. Future breaking changes:

- **v2.0:** May introduce async logging methods
- **v2.0:** May add support for OpenTelemetry
- **v2.0:** May replace correlation ID with W3C Trace Context

---

### 13.4 Migration Guide

**From No Logging:**
1. Install NuGet packages
2. Register `ILoggerService` in DI
3. Add middleware in `Program.cs`
4. Inject `ILoggerService` in constructors
5. Replace `Console.WriteLine` with `_logger.LogInformation`

**From ILogger<T>:**
1. Install packages and register middleware
2. Inject `ILoggerService` alongside `ILogger<T>`
3. Gradually migrate to `ILoggerService` for business logic
4. Keep `ILogger<T>` for framework/infrastructure logs

---

### 13.5 Support and Contact

**Documentation:** `/LOGGING_README.md`  
**Technical Owner:** Backend Team  
**Incident Response:** On-call engineer (PagerDuty)  

---

**End of Technical Specification**
