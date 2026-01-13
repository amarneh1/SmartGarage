using SmartGarage.Client.Models;

namespace SmartGarage.Client.Extensions;

public static class ProblemDetailsExtensions
{
    private const string DefaultErrorMessage = "An unknown error occurred.";

    public static string ToError(this ProblemDetails? source)
    {
        return source switch
        {
            null => DefaultErrorMessage,
            _ => source.Title!
        };
    }
}