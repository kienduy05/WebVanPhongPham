using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OpenQA.Selenium.DevTools.V139.Network;
using OpenQA.Selenium.Remote;

namespace WebVanPhongPham.Models.Authentication
{
    public class Authentication : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var response = context.HttpContext.Response;
            response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            response.Headers["Pragma"] = "no-cache";
            response.Headers["Expires"] = "0";
            string? username = session.GetString("Username");
            string? isAdmin = session.GetString("IsAdmin");

            // ❌ Nếu chưa đăng nhập
            if (string.IsNullOrEmpty(username))
            {
                // ✅ Phải ghi rõ area = ""
                context.Result = new RedirectToActionResult(
                    actionName: "Login",
                    controllerName: "Access",
                    routeValues: new { area = "" } // <-- thêm dòng này
                );
                return;
            }
            // ❌ Nếu user không phải admin mà cố vào khu vực admin
            var area = context.RouteData.Values["area"]?.ToString();
            if (area == "Admin" && isAdmin != "1")
            {
                context.Result = new RedirectToActionResult(
                    actionName: "Index",
                    controllerName: "Home",
                    routeValues: new { area = "" } // <-- thêm dòng này
                );
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
