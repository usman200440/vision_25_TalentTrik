using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace Vision_2025__GigHire_.Models.Job_Owner.filters
{
    public class JobBlocked : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Resolve the DbContext manually from HttpContext
            var db = context.HttpContext.RequestServices.GetService<GigHireContext>();

            // Group reports by job_id and get count
            var reportedJobs = db.reports
                                 .GroupBy(r => r.job_id)
                                 .Select(g => new { JobId = g.Key, Count = g.Count() })
                                 .Where(g => g.Count >= 3) // ✅ Example threshold
                                 .ToList();

            // Update status of jobs with high report count
            foreach (var reported in reportedJobs)
            {
                var job = db.job_Posts.FirstOrDefault(j => j.Id == reported.JobId);
                if (job != null && job.status != "delete")
                {
                    job.status = "delete";
                }
            }

            if (reportedJobs.Any())
            {
                db.SaveChanges();
            }

            base.OnActionExecuting(context);
        }
    }
}
