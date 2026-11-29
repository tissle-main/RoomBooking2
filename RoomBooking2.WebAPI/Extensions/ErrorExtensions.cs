using RoomBooking2.Domain.Errors;
using Microsoft.AspNetCore.Http.HttpResults;

namespace RoomBooking2.WebAPI.Extensions;

public static class ErrorExtensions
{
    public static int GetStatusCode(this ErrorType errorType)
    {
        return errorType switch
        {
            ErrorType.Failure => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Validation => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };
    }
    public static ProblemHttpResult ToProblemHttpResult(this Error error)
    {
        if(error.ErrorType is ErrorType.Validation)
        {
            return ToProblemHttpResult([error]);
        }
        else
        {
            return TypedResults.Problem(
                title: error.ErrorCode,
                detail: error.ErrorDescription,
                statusCode: error.ErrorType.GetStatusCode()
            );
        }
    }
    public static ProblemHttpResult ToProblemHttpResult(this IEnumerable<Error> errors)
    {
        Error[] errorArray = errors.ToArray();
        if(errorArray.Length == 0)
        {
            throw new ArgumentException("No errors was provided.", nameof(errors));
        }
        if(errorArray.All(error => error.ErrorType is ErrorType.Validation))
        {
            HttpValidationProblemDetails problemDetails = new()
            {
                Title = "General.Validation",
                Detail = "One or more validation errors have been occured.",
                Status = StatusCodes.Status422UnprocessableEntity,
                Errors = errorArray.Select(error =>
                {
                    return new KeyValuePair<string, string[]>(error.ErrorCode, [error.ErrorDescription]);
                }).ToDictionary()
            };
            return TypedResults.Problem(problemDetails);
        }
        return errorArray[0].ToProblemHttpResult();
    }
}