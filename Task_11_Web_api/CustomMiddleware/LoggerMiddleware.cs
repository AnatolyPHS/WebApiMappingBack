using Serilog.Context;

namespace Task_11_Web_api.Logger;

public class LoggerMiddleware : IMiddleware
{
    private const string CorrelationIdHeader = "X-Correlation-ID";
    private const string CustomUserHeader = "X-User-Identifier";
    
    private readonly ILogger<LoggerMiddleware> _logger;
    
    string userId = "Anonymous";
    
    public LoggerMiddleware(ILogger<LoggerMiddleware> logger)
    {
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        string correlationId;
        if (context.Request.Headers.TryGetValue(CorrelationIdHeader, out var value))
        {
            correlationId = value.FirstOrDefault() ?? Guid.NewGuid().ToString();
        }
        else
        {
            correlationId = Guid.NewGuid().ToString("N");
        }
        
        if (context.Request.Headers.TryGetValue(CustomUserHeader, out var userValues))
        {
            userId = userValues.FirstOrDefault() ?? "Anonymous";
        }
        
        context.Response.Headers.Add(CorrelationIdHeader, correlationId);
        string ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "UnknownIP";
        
        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("SourceIp", ipAddress))
        using (LogContext.PushProperty("UserId", userId))
        {
            {
                {
                    _logger.LogInformation(
                        "Incoming Request:{userId} {ipAddress} {method} {url} at {time} {body}",
                        userId,
                        ipAddress,
                        context.Request.Method,
                        context.Request.Path,
                        DateTime.UtcNow,
                        context.Response.Body);

                    await next(context);

                    _logger.LogInformation(
                        "Outgoing Response:{userId} {ipAddress} {statusCode} for {method} {url} at {time}, {body}",
                        userId,
                        ipAddress,
                        context.Response.StatusCode,
                        context.Request.Method,
                        context.Request.Path,
                        DateTime.UtcNow,
                        context.Response.Body);
                }
            }
        }
    }
}