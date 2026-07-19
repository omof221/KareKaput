using MediatR;
using Microsoft.Extensions.Logging;

namespace KareKaput.Application.Behaviors;

public sealed class LoggingBehaviour<TRequest, TResponse>(ILogger<LoggingBehaviour<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        logger.LogInformation("İstek işleniyor: {RequestName}", name);
        try
        {
            return await next();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "İstek hata verdi: {RequestName}", name);
            throw;
        }
    }
}
