namespace Capstone_dotnet.Logging
{
    /// <summary>
    /// Logger service interface that enforces structured logging standards
    /// and automatically includes correlation IDs in all logs.
    /// </summary>
    public interface ILoggerService
    {
        /// <summary>
        /// Logs informational message with optional structured properties.
        /// </summary>
        /// <param name="message">The log message template (not interpolated string)</param>
        /// <param name="properties">Anonymous object with properties for structured logging</param>
        void LogInformation(string message, object? properties = null);

        /// <summary>
        /// Logs warning message with optional structured properties.
        /// </summary>
        /// <param name="message">The log message template (not interpolated string)</param>
        /// <param name="properties">Anonymous object with properties for structured logging</param>
        void LogWarning(string message, object? properties = null);

        /// <summary>
        /// Logs error with exception and optional structured properties.
        /// </summary>
        /// <param name="ex">The exception to log</param>
        /// <param name="message">The log message template (not interpolated string)</param>
        /// <param name="properties">Anonymous object with properties for structured logging</param>
        void LogError(Exception ex, string message, object? properties = null);

        /// <summary>
        /// Logs critical error with exception and optional structured properties.
        /// </summary>
        /// <param name="ex">The exception to log</param>
        /// <param name="message">The log message template (not interpolated string)</param>
        /// <param name="properties">Anonymous object with properties for structured logging</param>
        void LogCritical(Exception ex, string message, object? properties = null);
    }
}
