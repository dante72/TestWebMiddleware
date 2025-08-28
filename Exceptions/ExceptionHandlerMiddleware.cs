using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace EnergomerWebApp.Presentation.Exceptions
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());

                var viewResult = new ViewResult()
                {
                    ViewName = "Error",
                    ViewData = CreateViewDataDictionary(ex)
                };
                
                var executor = context.RequestServices.GetRequiredService<IActionResultExecutor<ViewResult>>();
                var actionContext = CreateActionContext(context);

                await executor.ExecuteAsync(actionContext, viewResult);
            }
        }

        private ViewDataDictionary CreateViewDataDictionary(object? model)
        {
            var viewDataDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
            viewDataDictionary.Model = model;
            return viewDataDictionary;
        }

        private ActionContext CreateActionContext(HttpContext context)
        {
            var routeData = context.GetRouteData() ?? new RouteData();
            return new ActionContext(context, routeData, new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor());
        }
    }
}
