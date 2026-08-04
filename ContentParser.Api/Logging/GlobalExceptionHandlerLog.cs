namespace ContentParser.Api.Logging;

internal static partial class GlobalExceptionHandlerLog
{
    [LoggerMessage(
        EventId = 2011,
        Level = LogLevel.Information,
        Message = "Request handling failed with 400. TraceId={TraceId}")]
    public static partial void RequestHandlingFailedWithBadRequest(
        this ILogger logger,
        Exception exception,
        string traceId);

    [LoggerMessage(
        EventId = 2012,
        Level = LogLevel.Error,
        Message = "Unhandled exception. TraceId={TraceId}")]
    public static partial void UnhandledException(
        this ILogger logger,
        Exception exception,
        string traceId);
}
