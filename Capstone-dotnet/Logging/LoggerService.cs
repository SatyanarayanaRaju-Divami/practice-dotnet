using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Capstone_dotnet.Logging
{
    /// <summary>
    /// Production-ready logger service that wraps ILogger and enforces
    /// structured logging standards with automatic correlation ID inclusion.
    /// </summary>
    public class LoggerService : ILoggerService
    {
        private readonly ILogger<LoggerService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoggerService(ILogger<LoggerService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        /// <inheritdoc />
        public void LogInformation(string message, object? properties = null)
        {
            try
            {
                var correlationId = GetCorrelationId();
                
                if (properties != null)
                {
                    var propertyValues = GetPropertyValues(properties);
                    _logger.LogInformation("[{CorrelationId}] {Message} {@Properties}", 
                        correlationId, message, propertyValues);
                }
                else
                {
                    _logger.LogInformation("[{CorrelationId}] {Message}", 
                        correlationId, message);
                }
            }
            catch (Exception ex)
            {
                // Logging failures should never crash the application
                _logger.LogWarning(ex, "Failed to log information message");
            }
        }

        /// <inheritdoc />
        public void LogWarning(string message, object? properties = null)
        {
            try
            {
                var correlationId = GetCorrelationId();
                
                if (properties != null)
                {
                    var propertyValues = GetPropertyValues(properties);
                    _logger.LogWarning("[{CorrelationId}] {Message} {@Properties}", 
                        correlationId, message, propertyValues);
                }
                else
                {
                    _logger.LogWarning("[{CorrelationId}] {Message}", 
                        correlationId, message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to log warning message");
            }
        }

        /// <inheritdoc />
        public void LogError(Exception ex, string message, object? properties = null)
        {
            try
            {
                var correlationId = GetCorrelationId();
                
                if (properties != null)
                {
                    var propertyValues = GetPropertyValues(properties);
                    _logger.LogError(ex, "[{CorrelationId}] {Message} {@Properties}", 
                        correlationId, message, propertyValues);
                }
                else
                {
                    _logger.LogError(ex, "[{CorrelationId}] {Message}", 
                        correlationId, message);
                }
            }
            catch (Exception logEx)
            {
                _logger.LogWarning(logEx, "Failed to log error message");
            }
        }

        /// <inheritdoc />
        public void LogCritical(Exception ex, string message, object? properties = null)
        {
            try
            {
                var correlationId = GetCorrelationId();
                
                if (properties != null)
                {
                    var propertyValues = GetPropertyValues(properties);
                    _logger.LogCritical(ex, "[{CorrelationId}] {Message} {@Properties}", 
                        correlationId, message, propertyValues);
                }
                else
                {
                    _logger.LogCritical(ex, "[{CorrelationId}] {Message}", 
                        correlationId, message);
                }
            }
            catch (Exception logEx)
            {
                _logger.LogWarning(logEx, "Failed to log critical message");
            }
        }

        /// <summary>
        /// Retrieves the correlation ID from HttpContext.
        /// </summary>
        private string GetCorrelationId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            
            if (httpContext?.Items.TryGetValue("CorrelationId", out var correlationId) == true)
            {
                return correlationId?.ToString() ?? "NO-CORRELATION-ID";
            }
            
            return "NO-CORRELATION-ID";
        }

        /// <summary>
        /// Safely extracts property values from anonymous object.
        /// Prevents sensitive data from being logged.
        /// </summary>
        private Dictionary<string, object?> GetPropertyValues(object properties)
        {
            var result = new Dictionary<string, object?>();
            var propertyInfos = properties.GetType().GetProperties();

            foreach (var prop in propertyInfos)
            {
                var propName = prop.Name;
                var propValue = prop.GetValue(properties);

                // Security: Do NOT log sensitive fields
                if (IsSensitiveProperty(propName))
                {
                    result[propName] = "***REDACTED***";
                    continue;
                }

                result[propName] = propValue;
            }

            return result;
        }

        /// <summary>
        /// Identifies sensitive property names that should not be logged.
        /// </summary>
        private bool IsSensitiveProperty(string propertyName)
        {
            var sensitiveFields = new[]
            {
                "password", "passwordhash", "token", "secret", "apikey", 
                "authorization", "creditcard", "ssn", "auth"
            };

            return sensitiveFields.Any(field => 
                propertyName.Contains(field, StringComparison.OrdinalIgnoreCase));
        }
    }
}
