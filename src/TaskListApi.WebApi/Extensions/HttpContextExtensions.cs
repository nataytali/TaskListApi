namespace TaskListApi.WebApi.Extensions;

public static class HttpContextExtensions
{
    private const string UserIdHeader = "X-User-Id";

    /// <summary>
    /// Reads the current user's ID from the X-User-Id request header.
    /// Returns null if the header is missing or empty.
    /// </summary>
    public static string? GetCurrentUserId(this HttpContext context)
    {
        var value = context.Request.Headers[UserIdHeader].FirstOrDefault();
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
