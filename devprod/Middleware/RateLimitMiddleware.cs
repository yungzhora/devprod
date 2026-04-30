using System.Collections.Concurrent;
using devprod.Config;

public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private static ConcurrentDictionary<string, (int count, DateTime time)> requests = new();

    public RateLimitMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, AppSettings settings)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var now = DateTime.UtcNow;

        var entry = requests.GetOrAdd(ip, (0, now));

        if ((now - entry.time).TotalMinutes >= 1)
        {
            requests[ip] = (1, now);
        }
        else
        {
            if (entry.count >= settings.RateLimit.PermitLimit)
            {
                context.Response.StatusCode = 429;
                await context.Response.WriteAsync("Too many requests");
                return;
            }

            requests[ip] = (entry.count + 1, entry.time);
        }

        await _next(context);
    }
}