using Newtonsoft.Json;
using System.Net;

namespace EnergomerWebApp.Presentation.Exceptions
{
    public class TestMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;
        private readonly RequestDelegate _next;

        public TestMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            throw new NotImplementedException("TEST!");
        }
    }
}
