using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Serilog;

namespace TAHDCO.CustomeAttribute
{
    public class ConcurrentLogin : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            try
            {
                var userName = context.HttpContext.Session.GetString("UserName");

                if (!string.IsNullOrEmpty(userName))
                {
                    return;
                }
                else
                {
                    context.Result = new RedirectResult("/Home/Index");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }
    }
}
