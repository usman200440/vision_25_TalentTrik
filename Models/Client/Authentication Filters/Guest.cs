using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Vision_2025__GigHire_.Models.Authentication_Filters
{
    public class Guest : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.Session.GetString("user");

            if (!string.IsNullOrEmpty(user))
            {
                dynamic userdata = JsonConvert.DeserializeObject<dynamic>(user);

                int? roleId = userdata?.RoleId;

                if (roleId == null)
                {
                    context.Result = new RedirectToActionResult("Index", "Home", null);
                    return;
                }

                switch (roleId)
                {
                    case 1:
                        context.Result = new RedirectToActionResult("Index", "Admin", null);
                        return;

                    case 2:
                        context.Result = new RedirectToActionResult("Index", "Freelance", null);
                        return;

                    case 3:
                        context.Result = new RedirectToActionResult("Index", "JobAdmin", null);
                        return;

                    case 4:
                        context.Result = new RedirectToActionResult("Index", "Client", null);
                        return;

                    default:
                        context.Result = new RedirectToActionResult("Index", "Home", null);
                        return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
}
