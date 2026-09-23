using System.Data;
using Microsoft.AspNetCore.Diagnostics;
using EntityFramework.Exceptions.Common;
using Microsoft.AspNetCore.Mvc;
namespace Blog_API.Exceptions;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler

{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError($"An Error Occured:{exception.GetType()} \n Error Message:{exception.Message} \n Stack Trace:{exception.StackTrace}");
        httpContext.Response.StatusCode = exception switch
        {
            BadRequestException => StatusCodes.Status500InternalServerError,
            NotFoundException => StatusCodes.Status404NotFound,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            ConflictException or UniqueConstraintException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Type = exception.GetType().FullName,
                Title = "An Exception Occured",
                Detail = exception.Message
            }
        });
    }
}