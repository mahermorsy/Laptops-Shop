using Microsoft.AspNetCore.Mvc.Filters;

namespace LapshopPro.Filters
{
    public class FilterAuthorization : ActionFilterAttribute 
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string controllerName = context.RouteData.Values["controller"]?.ToString() ?? string.Empty;  
            //string actionName = context.RouteData.Values["action"]?.ToString() ?? string.Empty;
            string actionName = context.HttpContext.Request.RouteValues["action"].ToString();
            // Custom authorization logic can be added here
            base.OnActionExecuting(context);
        }   

    }
}
