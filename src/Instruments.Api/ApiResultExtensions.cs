using Instruments.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Instruments.Api;

internal static class ApiResultExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> success) =>
        result.IsSuccess
            ? success(result.Value!)
            : result.Error!.Type switch
            {
                ErrorType.NotFound => Results.NotFound(Problem(result.Error)),
                ErrorType.Conflict => Results.Conflict(Problem(result.Error)),
                ErrorType.Validation => Results.BadRequest(Problem(result.Error)),
                _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError,
                    title: result.Error.Code, detail: result.Error.Description)
            };

    private static HttpValidationProblemDetails Problem(Error error) =>
        new(new Dictionary<string, string[]> { [error.Code] = [error.Description] });
}
