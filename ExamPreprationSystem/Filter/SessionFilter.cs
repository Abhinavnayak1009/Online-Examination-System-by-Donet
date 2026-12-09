using Microsoft.AspNetCore.Mvc.Filters;

namespace ExamPreprationSystem.Filter
{
    public class SessionFilter  : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetString("Email") == null)
            {
                context.HttpContext.Response.Redirect("/Login/Login");
            }

        }
    }
}
