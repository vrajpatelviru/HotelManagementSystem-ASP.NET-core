using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HotelManagementSystem.Controllers
{
    public class BaseUserController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // 🚫 If ADMIN is logged in, block user pages
            if (User.Identity.IsAuthenticated && User.IsInRole("admin"))
            {
                context.Result = new RedirectResult("/admin/dashboard");
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
