using Microsoft.AspNetCore.Diagnostics;

namespace HeavyCode.Api.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            Console.WriteLine($"[GlobalExceptionHandler] {exception.GetType().Name}: {exception.Message}");

            if (exception is OperationCanceledException)
            {
                httpContext.Response.StatusCode = 499;
                await httpContext.Response.WriteAsJsonAsync(
                    new { erro = "Operação cancelada pelo cliente." },
                    cancellationToken);
                return true;
            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(
                new { erro = "Erro interno do servidor.", detalhe = exception.Message },
                cancellationToken);
            return true;
        }
    }
}
