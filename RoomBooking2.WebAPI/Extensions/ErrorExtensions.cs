using RoomBooking2.Domain.Errors;
using Microsoft.AspNetCore.Http.HttpResults;

namespace RoomBooking2.WebAPI.Extensions;

public static class ErrorExtensions
{
    public static ValidationProblem ToValidationProblem(this IEnumerable<Error> errors)
    {
        return TypedResults.ValidationProblem(
            errors: errors.Select(error =>
            {
                return new KeyValuePair<string, string[]>(error.ErrorCode, [error.ErrorDescription]);
            }),
            title: "General.Validation",
            detail: "One or more validation errors have been occured."
        );
    }
    public static ProblemHttpResult ToProblemHttpResult(this Error error, int statusCode = StatusCodes.Status400BadRequest)
    {
        return TypedResults.Problem(
            title: error.ErrorCode,
            detail: error.ErrorDescription,
            statusCode: statusCode
        );
    }
}