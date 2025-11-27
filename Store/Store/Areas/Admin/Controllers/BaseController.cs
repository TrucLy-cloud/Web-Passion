using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        // Chạy trước mọi Action để kiểm tra quyền
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var role = Session["Role"] as string;
            if (role == null || role.Trim() != "A")
            {
                TempData["Error"] = "Bạn không có quyền truy cập Admin!";
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(new { area = "", controller = "Account", action = "Login" }));
            }
            base.OnActionExecuting(filterContext);
        }
    }
}