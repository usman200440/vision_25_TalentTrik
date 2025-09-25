using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Vision_2025__GigHire_.Models.Authentication_Filters
{
    public class Client : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(user))
            {
                context.Result = new RedirectToActionResult("Index", "Home", null);
                return;
            }

            dynamic userdata = JsonConvert.DeserializeObject<dynamic>(user);

            // ❌ Block if RoleId is null or not 4
            if (userdata == null || userdata.RoleId != 4)
            {
                context.Result = new RedirectToActionResult("Index", "Home", null);
                return;
            }

            // ✅ Else: Allow all Client controller actions to execute
            base.OnActionExecuting(context);
        }
    }
}
