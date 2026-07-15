using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Filters
{
    public class LogActionFilter : IActionFilter
    {
        private readonly ILogger<LogActionFilter> _logger;

        public LogActionFilter(ILogger<LogActionFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation(
                "Executing {Controller}/{Action} at {Time}",
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"],
                DateTime.UtcNow);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation(
                "Executed {Controller}/{Action} at {Time}",
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"],
                DateTime.UtcNow);
        }
    }
}
