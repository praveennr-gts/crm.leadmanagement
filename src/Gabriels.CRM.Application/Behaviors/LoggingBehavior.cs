using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Gabriels.CRM.Application.Behaviors;

/// <summary>
/// Replaces AsyncLoggingInterceptor (Castle DynamicProxy) from the legacy Common project.
/// Logs request name, arguments, elapsed time, and exceptions.
/// Preserves exact semantics: entry log + exception log (CRMException wrapper).
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var requestName = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();

        logger.LogInformation("Handling {RequestName} {@Request}", requestName, request);

        try
        {
            var response = await next();
            sw.Stop();
            logger.LogInformation(
                "Handled {RequestName} in {ElapsedMs}ms",
                requestName, sw.ElapsedMilliseconds);
            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();
            logger.LogError(
                ex,
                "Error handling {RequestName} after {ElapsedMs}ms: {ErrorMessage}",
                requestName, sw.ElapsedMilliseconds, ex.Message);
            throw;
        }
    }
}
