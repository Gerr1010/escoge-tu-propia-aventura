using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebMVC.Filtros
{
    public class SoloAdministradorAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string rol = context.HttpContext.Session.GetString("rol");

            if (rol != "Administrador")
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}