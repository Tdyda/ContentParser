using ContentParser.Application.Common.Errors;
using CSharpFunctionalExtensions;
using IResult = Microsoft.AspNetCore.Http.IResult;

namespace ContentParser.Api.Http;

internal static class ResultExtensions
{
    internal static IResult ToHttpResult<T>(this Result<T, AppError> result)
    {
        return result.ToHttpResult(static value => TypedResults.Ok(value));
    }

    internal static IResult ToHttpResult<T>(
        this Result<T, AppError> result,
        Func<T, IResult> onSuccess)
    {
        return result.IsSuccess
            ? onSuccess(result.Value)
            : result.Error.ToProblemHttpResult();
    }

    private static IResult ToProblemHttpResult(this AppError error)
    {
        return error switch
        {
            AppError.Validation validation => TypedResults.ValidationProblem(
                validation.Errors.ToDictionary(static x => x.Key, static x => x.Value)),

            AppError.NotFound notFound => TypedResults.Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: notFound.Message,
                extensions: CreateExtensions(notFound.Code)),

            _ => TypedResults.Problem(
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }

    private static Dictionary<string, object?>? CreateExtensions(string? code)
    {
        return string.IsNullOrWhiteSpace(code)
            ? null
            : new Dictionary<string, object?>
            {
                ["code"] = code
            };
    }
}