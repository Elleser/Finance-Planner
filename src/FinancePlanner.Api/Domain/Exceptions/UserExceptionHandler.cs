namespace FinancePlanner.Api.Domain.Exceptions;

public class UserExceptionHandler(ILogger<UserExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is UserAlreadyExistsException)
        {
            logger.LogWarning(
                "Попытка регистрации существующего пользователя");

            httpContext.Response.StatusCode =
                StatusCodes.Status409Conflict;

            var problemDetails = new ProblemDetails()
            {
                Title = "Conflict",
                Status = StatusCodes.Status409Conflict,
                Detail = exception.Message,
            };
        
            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);
            
            return true;
        }

        if (exception is InvalidCredentialsException)
        {
            logger.LogWarning(
                "Попытка аутентификации пользователя");

            httpContext.Response.StatusCode =
                StatusCodes.Status401Unauthorized;

            var problemDetails = new ProblemDetails()
            {
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = exception.Message,
            };
        
            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);
            
            return true;
        }

        return false;
    }
}