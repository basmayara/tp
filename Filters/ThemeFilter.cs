using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication3.Filters
{
    public class ThemeFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            var cookies = request.Cookies;

            string theme = cookies["theme"] ?? "light";

            context.HttpContext.Items["theme"] = theme;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
