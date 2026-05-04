using BookNest.Domain.Common.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Threading.Tasks;

namespace BookNest.API.Middleware
{
    public class GlobalExceptionMiddleware : IMiddleware
    {
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);

                // Handle 401/403 after the pipeline has executed if no exception was thrown
                if (context.Response.StatusCode == (int)HttpStatusCode.Unauthorized && !context.Response.HasStarted)
                {
                    await HandleUnauthorizedAsync(context);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleUnauthorizedAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            var response = new BaseApiResponse
            {
                Success = false,
                Message = context.Response.Headers.ContainsKey("Token-Expired")
                    ? "Your session has expired. Please log in again or refresh your token."
                    : "You are not authorized to access this resource."
            };

            await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new BaseApiResponse
            {
                Success = false,
                Message = "An internal server error occurred. Please try again later."
            };

            await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
        }
    }
}
