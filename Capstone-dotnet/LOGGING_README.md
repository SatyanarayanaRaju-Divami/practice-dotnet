# Production-Ready Logging Implementation

## Overview
This project implements a comprehensive, production-ready logging solution using Serilog with structured logging, correlation IDs, and Azure Application Insights integration.

## Architecture

### Components

#### 1. ILoggerService Interface (`Logging/ILoggerService.cs`)
- Provides standardized logging methods
- Enforces structured logging patterns
- Methods: `LogInformation`, `LogWarning`, `LogError`, `LogCritical`

#### 2. LoggerService Implementation (`Logging/LoggerService.cs`)
- Wraps `Microsoft.Extensions.Logging.ILogger`
- Automatically includes correlation ID in all logs
- Security: Redacts sensitive fields (passwords, tokens, etc.)
- Non-blocking: Logging failures never crash the application
- Supports structured properties via anonymous objects

#### 3. CorrelationIdMiddleware (`Logging/CorrelationIdMiddleware.cs`)
- Reads `X-Correlation-Id` from request headers
- Generates GUID if missing
- Adds correlation ID to response headers
- Pushes correlation ID into Serilog's LogContext
- Ensures end-to-end request tracing

## Configuration

### appsettings.json (Development)
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.AspNetCore": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Async",
        "Args": {
          "configure": [
            { "Name": "Console" }
          ]
        }
      }
    ],
    "Enrich": [ "FromLogContext", "WithThreadId", "WithEnvironmentName" ]
  }
}
```

### appsettings.Production.json
- Includes Azure Application Insights sink
- Replace `YOUR_APPLICATION_INSIGHTS_CONNECTION_STRING_HERE` with actual connection string
- Optimized log levels for production

## Usage Examples

### In Controllers
```csharp
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILoggerService _logger;

    public AuthController(IAuthService authService, ILoggerService logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto dto)
    {
        _logger.LogInformation("User registration started", new { Email = dto.Email });
        
        try
        {
            var result = await _authService.RegisterUserAsync(dto, "User");
            
            _logger.LogInformation("User registration successful", new { 
                Email = dto.Email, 
                UserType = "User" 
            });
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "User registration failed", new { Email = dto.Email });
            return BadRequest(ex.Message);
        }
    }
}
```

### In Services
```csharp
public class PolicyService : IPolicyService
{
    private readonly ILoggerService _logger;
    
    public PolicyService(ILoggerService logger)
    {
        _logger = logger;
    }
    
    public async Task<Policy> CreatePolicy(PolicyDto dto)
    {
        _logger.LogInformation("Creating policy", new { 
            PolicyName = dto.Name,
            Premium = dto.Premium 
        });
        
        // ... implementation
    }
}
```

## Security Features

### Automatic Redaction
The LoggerService automatically redacts sensitive fields:
- password / passwordhash
- token
- secret
- apikey
- authorization
- creditcard
- ssn
- auth

Example:
```csharp
_logger.LogInformation("User data", new { 
    Email = "user@example.com",
    Password = "secret123"  // Will be logged as "***REDACTED***"
});
```

## Correlation ID Flow

1. **Client sends request** → Includes `X-Correlation-Id` header (optional)
2. **CorrelationIdMiddleware** → Reads or generates correlation ID
3. **LogContext** → Correlation ID pushed for entire request lifetime
4. **All logs** → Automatically include correlation ID
5. **Response** → Includes `X-Correlation-Id` in headers

Example log output:
```
[14:23:45 INF] [abc123-def456-ghi789] User registration started {"Email":"user@example.com"}
[14:23:46 INF] [abc123-def456-ghi789] User registration successful {"Email":"user@example.com","UserType":"User"}
```

## NuGet Packages Installed

```xml
<PackageReference Include="Serilog.AspNetCore" Version="10.0.0" />
<PackageReference Include="Serilog.Sinks.ApplicationInsights" Version="5.0.0" />
<PackageReference Include="Serilog.Sinks.Async" Version="2.1.0" />
<PackageReference Include="Serilog.Enrichers.Environment" Version="3.0.1" />
<PackageReference Include="Serilog.Enrichers.Thread" Version="4.0.0" />
```

## Testing the Implementation

### 1. Run the application
```bash
dotnet run
```

### 2. Test with correlation ID
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -H "X-Correlation-Id: test-correlation-123" \
  -d '{
    "name": "Test User",
    "email": "test@example.com",
    "password": "password123"
  }'
```

### 3. Check logs
- Correlation ID appears in all log entries for the request
- Response includes `X-Correlation-Id` header
- Structured properties are logged as JSON

## Best Practices

### ✅ DO
- Use structured logging with anonymous objects
- Log at appropriate levels (Info, Warning, Error, Critical)
- Include relevant context properties
- Use correlation IDs for distributed tracing
- Let LoggerService handle sensitive data redaction

### ❌ DON'T
- Use string interpolation: `$"User {email} logged in"` 
- Log sensitive data directly
- Reference Serilog directly in business code
- Block on logging operations
- Swallow logging exceptions

## Azure Application Insights Setup

1. Create Application Insights resource in Azure
2. Copy the connection string
3. Update `appsettings.Production.json`:
```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "ApplicationInsights",
        "Args": {
          "connectionString": "InstrumentationKey=xxx;IngestionEndpoint=https://..."
        }
      }
    ]
  }
}
```

## Environment-Specific Logging

- **Development**: Console output with detailed formatting
- **Production**: Azure Application Insights + minimal console output
- **Configuration**: Automatically loads environment-specific appsettings

## Performance Considerations

- **Async sinks**: All sinks wrapped in async to prevent blocking
- **Non-blocking**: Logging failures are caught and logged as warnings
- **Batching**: Application Insights batches telemetry automatically
- **Minimal allocations**: Structured logging avoids string allocations

## Troubleshooting

### Logs not appearing
- Check `Serilog:MinimumLevel` configuration
- Verify middleware order in `Program.cs`
- Ensure `ILoggerService` is registered in DI

### Correlation ID missing
- Verify `UseCorrelationId()` is called before other middleware
- Check `X-Correlation-Id` header in request/response

### Application Insights not receiving logs
- Verify connection string is correct
- Check network connectivity to Azure
- Review Application Insights ingestion limits

## Summary

This logging implementation provides:
- ✅ Production-ready architecture
- ✅ Structured logging with correlation IDs
- ✅ Automatic sensitive data redaction
- ✅ Azure Application Insights integration
- ✅ Non-blocking, failure-resistant logging
- ✅ Clean separation of concerns
- ✅ Easy to test and maintain
