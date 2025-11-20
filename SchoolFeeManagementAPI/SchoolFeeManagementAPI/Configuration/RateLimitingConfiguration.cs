using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace SchoolFeeManagementAPI.Configuration
{
    public static class RateLimitingConfiguration
    {
        public static void AddRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                // Authentication endpoints rate limiting
                options.AddPolicy("AuthPolicy", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5, // 5 attempts
                            Window = TimeSpan.FromMinutes(15), // per 15 minutes
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 2
                        }));

                // Student registration rate limiting
                options.AddPolicy("StudentRegPolicy", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 3, // 3 registrations
                            Window = TimeSpan.FromHours(1), // per hour
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 1
                        }));

                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = 429;
                    await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", cancellationToken: token);
                };
            });
        }
    }
}