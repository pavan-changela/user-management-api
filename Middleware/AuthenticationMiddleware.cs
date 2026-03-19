namespace UserManagementAPI.Middleware;

/// <summary>
/// Validates the Authorization: Bearer &lt;token&gt; header on every request.
/// Swagger UI paths are exempted so the API can still be explored without a token.
/// Returns 401 Unauthorized for missing or invalid tokens.
/// </summary>
public class AuthenticationMiddleware(RequestDelegate next, IConfiguration config)
{
    // Paths that do not require a token (Swagger UI / OpenAPI spec)
    private static readonly string[] _publicPaths =
    [
        "/swagger",
        "/favicon.ico"
    ];

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Skip auth for public paths
        if (_publicPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
        {
            await next(context);
            return;
        }

        if (!TryExtractToken(context, out var token) || !IsValidToken(token!))
        {
            context.Response.StatusCode  = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"error\":\"Unauthorized. A valid Bearer token is required.\"}");
            return;
        }

        await next(context);
    }

    private static bool TryExtractToken(HttpContext context, out string? token)
    {
        token = null;
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return false;

        token = authHeader["Bearer ".Length..].Trim();
        return !string.IsNullOrWhiteSpace(token);
    }

    private bool IsValidToken(string token)
    {
        // Valid tokens are read from configuration (appsettings.json → "Auth:ValidTokens")
        // so they can be rotated without redeploying.
        var validTokens = config.GetSection("Auth:ValidTokens").Get<string[]>() ?? [];
        return validTokens.Contains(token, StringComparer.Ordinal);
    }
}
