namespace EnergomerWebApp.Presentation.Exceptions
{
    public static class TestMiddlewareExtensions
    {
        public static void UseExceptionHandlerMiddleware2(this IApplicationBuilder app)
        {
            app.UseMiddleware<TestMiddleware>();
        }
    }
}
