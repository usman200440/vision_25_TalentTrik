using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace Vision_2025__GigHire_.Models.Job_Owner.filters
{
    public class JobexpiryFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Resolve the DbContext manually from HttpContext
            var db = context.HttpContext.RequestServices.GetService<GigHireContext>();

            var expiredJobs = db.job_Posts
                                .Where(x => x.JobExpiryDate < DateTime.Now && x.status != "expire")
                                .ToList();

            foreach (var job in expiredJobs)
            {
                job.status = "delete";
            }

            if (expiredJobs.Any())
            {
                db.SaveChanges();
            }

            base.OnActionExecuting(context);
        }
    }
}
