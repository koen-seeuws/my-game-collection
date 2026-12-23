using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Services;
using MyGameCollection.Application.Abstractions.Services.Pictures;

namespace MyGameCollection.Presentation.Server.Api;

/// <summary>
/// Turns the exceptions the use cases throw into problem details, one status code per kind of exception, so the
/// browser app can throw the same exception again and show its (user-facing) message.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>400 with an <c>errors</c> list: <see cref="CommandValidationException"/>.</item>
/// <item>400: <see cref="ArgumentException"/>, invalid input caught by the domain.</item>
/// <item>400: <see cref="PictureDownloadException"/>, there is no usable picture at the URL.</item>
/// <item>403: <see cref="UnauthorizedAccessException"/>.</item>
/// <item>404: <see cref="KeyNotFoundException"/>, the item does not exist (anymore).</item>
/// <item>409: <see cref="InvalidOperationException"/>, not possible in the item's current state.</item>
/// <item>503: <see cref="CatalogUnavailableException"/>, IGDB or ScanDex could not be reached.</item>
/// <item>503: <see cref="PictureStorageUnavailableException"/>, the picture storage could not be reached.</item>
/// </list>
/// </remarks>
public sealed class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (status, title) = context.Exception switch
        {
            CommandValidationException => (StatusCodes.Status400BadRequest, "The input is not valid."),
            ArgumentException => (StatusCodes.Status400BadRequest, "The input is not valid."),
            PictureDownloadException => (StatusCodes.Status400BadRequest, "The picture could not be downloaded."),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Not allowed."),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not found."),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Not possible right now."),
            CatalogUnavailableException => (StatusCodes.Status503ServiceUnavailable, "The catalog is unavailable."),
            PictureStorageUnavailableException => (StatusCodes.Status503ServiceUnavailable, "The picture storage is unavailable."),
            _ => (0, null)
        };
        if (title is null)
            return;

        var problem = new ProblemDetails { Status = status, Title = title, Detail = context.Exception.Message };
        if (context.Exception is CommandValidationException validation)
            problem.Extensions["errors"] = validation.Errors;

        context.Result = new ObjectResult(problem) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
