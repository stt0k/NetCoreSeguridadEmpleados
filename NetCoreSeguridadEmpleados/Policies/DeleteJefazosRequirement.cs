using Microsoft.AspNetCore.Authorization;
using NetCoreSeguridadEmpleados.Repositories;
using System.Security.Claims;

namespace NetCoreSeguridadEmpleados.Policies
{
    public class DeleteJefazosRequirement : AuthorizationHandler<DeleteJefazosRequirement>, IAuthorizationRequirement
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, DeleteJefazosRequirement requirement)
        {
            if (context.Resource is HttpContext httpContext)
            {
                var repo = httpContext.RequestServices.GetService<RepositoryHospital>();
                
                if (repo != null && context.User.Identity.IsAuthenticated)
                {
                    string idEmpleadoString = context.User.FindFirstValue("IdEmpleado");
                    
                    if (!string.IsNullOrEmpty(idEmpleadoString))
                    {
                        int idEmpleado = int.Parse(idEmpleadoString);
                        
                        var subordinados = await repo.GetSubordinados(idEmpleado);
                        
                        if (subordinados != null && subordinados.Count > 0)
                        {
                            context.Succeed(requirement);
                        }
                        else
                        {
                            context.Fail();
                        }
                    }
                    else
                    {
                        context.Fail();
                    }
                }
                else
                {
                    context.Fail();
                }
            }
            else
            {
                context.Fail();
            }
        }
    }
}

