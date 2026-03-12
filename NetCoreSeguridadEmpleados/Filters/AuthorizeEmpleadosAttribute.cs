using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NetCoreSeguridadEmpleados.Repositories;

namespace NetCoreSeguridadEmpleados.Filters
{
    public class AuthorizeEmpleadosAttribute :
        AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //POR AHORA, SOLAMENTE NOS INTERESA 
            //VALIDAR SI EXISTE O NO EL EMPLEADO
            var user = context.HttpContext.User;
            //NECESITAMOS EL ACTION Y EL CONTROLLER DE DONDE EL
            //USUARIO HA PULSADO
            //PARA ELLO, TENEMOS RouteValues QUE CONTIENE
            //LA INFO
            string controller = context.RouteData.Values["controller"].ToString();
            string action = context.RouteData.Values["action"].ToString();
            var id = context.RouteData.Values["id"];

            ITempDataProvider provider = context.HttpContext.RequestServices.GetService<ITempDataProvider>();

            //ESTA CLASE CONTIENE EL TEMPDATA DE NUESTRA APP
            var tempData = provider.LoadTempData(context.HttpContext);

            //ALMACENAMOS LA INFORMACION
            tempData["controller"] = controller;
            tempData["action"] = action;

            if (id != null)
            {
                tempData["id"] = id.ToString();
            }
            else
            {
                tempData.Remove("id");
            }
            //REASIGNAMOS EL TEMPDATA PARA NUESTRA APP
            provider.SaveTempData(context.HttpContext, tempData);


            if (user.Identity.IsAuthenticated == false)
            {
                context.Result = GetRoute("Managed", "Login");
            }
        }

        //EN ALGUNO MOMENTO TENDREMOS MAS REDIRECCIONES QUE SOLO 
        //A LOGIN, POR LO QUE CREAMOS UN METODO PARA REDIRECCIONAR
        private RedirectToRouteResult GetRoute
            (string controller, string action)
        {
            RouteValueDictionary ruta =
                new RouteValueDictionary(new
                {
                    controller = controller,
                    action = action,
                });
            RedirectToRouteResult result =
                new RedirectToRouteResult(ruta);
            return result;
        }
    }
}
