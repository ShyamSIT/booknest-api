using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.API.Middleware
{
    public class RequestLoggingMiddleware : IMiddleware
    {
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();
            var request = context.Request;
            
            // Log Request
            _logger.LogInformation("HTTP Request Information: Schema: {Schema} | Host: {Host} | Path: {Path} | QueryString: {QueryString} | Method: {Method}",
                request.Scheme, request.Host, request.Path, request.QueryString, request.Method);

            // Enable buffering so the body can be read multiple times (e.g. by this logger and then by a controller)
            request.EnableBuffering();

            await next(context);

            stopwatch.Stop();

            // Log Response
            _logger.LogInformation("HTTP Response Information: StatusCode: {StatusCode} | Duration: {Duration}ms",
                context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}
