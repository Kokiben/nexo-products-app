using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


namespace products_back.Config
{
    public class JwtAuthFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            var user = filterContext.HttpContext.User;

            if(!user.Identity.IsAuthenticated)
            {
                filterContext.Result = new UnauthorizedResult();
            }

        }
       
    }
}
