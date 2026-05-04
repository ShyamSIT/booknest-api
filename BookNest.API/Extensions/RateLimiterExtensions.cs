using Microsoft.AspNetCore.RateLimiting;

namespace BookNest.API.Extensions
{
    public static class RateLimiterExtensions
    {
        public static IServiceCollection AddApplicationRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;

                // OTP Rate Limiting Policy
                options.AddFixedWindowLimiter(
                    "OtpPolicy",
                    limiterOptions =>
                    {
                        limiterOptions.PermitLimit = 1;

                        limiterOptions.Window =
                            TimeSpan.FromMinutes(1);

                        limiterOptions.QueueLimit = 0;

                        limiterOptions.AutoReplenishment = true;
                    });
            });
            return services;
        }

        public static IApplicationBuilder UseApplicationRateLimiting(
        this IApplicationBuilder app)
        {
            app.UseRateLimiter();

            return app;
        }
    }
}
