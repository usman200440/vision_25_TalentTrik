using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Stripe;
using Stripe.Checkout;
using Vision_2025__GigHire_.Models;
using Vision_2025__GigHire_.Models.Authentication_Filters;
using Vision_2025__GigHire_.Models.Client;
using Vision_2025__GigHire_.Models.Mails;

namespace Vision_2025__GigHire_.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [Admin]
    public class AdminController : Controller
    {
        public GigHireContext _db;
        IHostEnvironment env;
        private readonly string _secretKey;
        private readonly string _publishableKey;
        private readonly string _defaultkey;
        public AdminController(GigHireContext db, IHostEnvironment en,IConfiguration config)
        {
            _db = db;
            env = en;
            // Test keys hi use karo
            _secretKey = config["Stripe:SecretKey"]; // sk_test_xxx
            _publishableKey = config["Stripe:PublishableKey"]; // pk_test_xxx
            _defaultkey = config["Stripe:DefaultAccountId"];
            StripeConfiguration.ApiKey = _secretKey;
        }
        public IActionResult Index()
        {
            var gigs = _db.gigs
                .Include(g => g.Orders)
                .Where(g => g.blocked != "blocked")
                .Select(g => new
                {
                    g.GigId,
                    g.Title,

                    TotalOrders = g.Orders.Count(),

                    PendingOrders = g.Orders.Count(o => o.Status.ToLower() == "pending" || o.Status.ToLower() == "satisfied"),
                    CompletedOrders = g.Orders.Count(o => o.Status.ToLower() == "completed"),
                    RejectedOrders = g.Orders.Count(o => o.Status.ToLower() == "rejected"),
                    CheckingOrders = g.Orders.Count(o => o.Status.ToLower() == "client_checking"),

                    // ✅ Completed orders ka total amount
                    CompletedAmount = g.Orders
                        .Where(o => o.Status.ToLower() == "completed")
                        .Sum(o => (decimal?)o.Amount) ?? 0m,

                    // ✅ Rejected orders ka total amount
                    RejectedAmount = g.Orders
                        .Where(o => o.Status.ToLower() == "rejected")
                        .Sum(o => (decimal?)o.Amount) ?? 0m
                })
                .ToList();

            // 🔹 10% Cut Calculation
            var totalCompletedAmount = gigs.Sum(g => g.CompletedAmount);
            var totalCut = totalCompletedAmount * 0.10m; // 10% cut

            // 🔹 Other Counts
            var freelancerCount = _db.registers.Count(x => x.role_id == 2);
            var jobOwnerCount = _db.registers.Count(x => x.role_id == 3);
            var clientCount = _db.registers.Count(x => x.role_id == 4);
            var jobsCount = _db.job_Posts.Count();
            var gigsCount = _db.gigs.Count();

            // 🔹 Send Data via ViewBag
            ViewBag.Gigs = gigs;
            ViewBag.Freelancers = freelancerCount;
            ViewBag.JobOwners = jobOwnerCount;
            ViewBag.Clients = clientCount;
            ViewBag.Jobs = jobsCount;
            ViewBag.GigsCount = gigsCount;
            ViewBag.TotalCompletedAmount = totalCompletedAmount;
            ViewBag.TotalCut = totalCut;

            return View();
        }


        public IActionResult ResumeTemplate()
        {
            var template = _db.resumeTemplates.ToList();
            TempData["template"] = template;
            return View();
        }

        [HttpPost]
        public IActionResult ResumeTemplate(ResumeTemplate rt, IFormFile template_images)
        {
            
            var existingTemplate = _db.resumeTemplates
                .Where(x => x.template_id == rt.template_id)
                .FirstOrDefault();

            if (existingTemplate != null)
            {
                SetCookie("error-msg", "Template ID already exists");
                return RedirectToAction("ResumeTemplate");
            }

            if (template_images == null || template_images.Length == 0)
            {
                SetCookie("error-msg", "Template image is required");
                return RedirectToAction("ResumeTemplate");
            }

            string uploadsFolder = Path.Combine(env.ContentRootPath, "wwwroot", "templates");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(template_images.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                template_images.CopyTo(stream);
            }

            rt.template_images = uniqueFileName;

            _db.resumeTemplates.Add(rt);
            _db.SaveChanges();

            SetCookie("success-msg", "Resume Template uploaded successfully");
            return RedirectToAction("ResumeTemplate");
        }

        [HttpGet]
        public IActionResult ResumeActivate(int id)
        {
            var template = _db.resumeTemplates.Where(x=>x.Id==id).FirstOrDefault();
            if(id== null)
            {
                return RedirectToAction("ResumeTemplate");
            }
            if(template.status == "active")
            {
                template.status = "deactive";
                _db.SaveChanges();
                SetCookie("success-msg", "Resume Template Deactivated Successfully");
            }
            else
            {
                template.status = "active";
                _db.SaveChanges();
                SetCookie("success-msg", "Resume Template Active Successfully");
            }
            return RedirectToAction("ResumeTemplate");
        }


        [HttpPost]
        public IActionResult ResumeImageChange(int id, IFormFile template_images)
        {

            var existingTemplate = _db.resumeTemplates
                .Where(x => x.Id == id)
                .FirstOrDefault();

            if (template_images == null || template_images.Length == 0)
            {
                SetCookie("error-msg", "Template image is required");
                return RedirectToAction("ResumeTemplate");
            }

            string uploadsFolder = Path.Combine(env.ContentRootPath, "wwwroot", "templates");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(template_images.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                template_images.CopyTo(stream);
            }

            existingTemplate.template_images = uniqueFileName;
            _db.SaveChanges();

            SetCookie("success-msg", "Resume Template updated successfully");
            return RedirectToAction("ResumeTemplate");
        }

        public IActionResult Payment()
        {
            var data = _db.orders.Include(u=>u.User).ThenInclude(p=>p.payment).Include(g=>g.Gig).ThenInclude(s=>s.User).ThenInclude(p => p.payment).Where(y=>y.Status == "satisfied").ToList();
            ViewBag.PublishableKey = _publishableKey;
            return View(data);
        }

        [HttpPost]
        public IActionResult CreateCheckoutSession(string developerAccountId, string actionType, int payment,int orderid)
        {
            try
            {
                // ✅ Validate Developer Account ID
                if (string.IsNullOrWhiteSpace(developerAccountId))
                {
                    TempData["Error"] = "❌ Developer Account ID is required!";
                    return Json(new { error = "Developer Account ID is required!" });
                }

                // ✅ Decide Success URL based on actionType
                string successUrl;
                if (!string.IsNullOrWhiteSpace(actionType) && actionType.Equals("Accept", StringComparison.OrdinalIgnoreCase))
                {
                    successUrl = Url.Action("Success", "Admin", new {id = orderid}, Request.Scheme);
                }
                else
                {
                    successUrl = Url.Action("Rejected", "Admin", new { id = orderid }, Request.Scheme);
                }

                // ✅ Stripe Session Creation
                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = payment * 100, // Convert to cents
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Gig Payment"
                        }
                    },
                    Quantity = 1
                }
            },
                    Mode = "payment",
                    SuccessUrl = successUrl,
                    CancelUrl = Url.Action("Cancel", "Admin", null, Request.Scheme),
                    PaymentIntentData = new SessionPaymentIntentDataOptions
                    {
                        TransferData = new SessionPaymentIntentDataTransferDataOptions
                        {
                            Destination = developerAccountId // ✅ Stripe account to send money
                        }
                    }
                };

                var service = new SessionService();
                var session = service.Create(options);

                TempData["Success"] = "✅ Payment session created successfully.";
                return Json(new { id = session.Id });
            }
            catch (StripeException ex)
            {
                TempData["Error"] = $"❌ Stripe Error: {ex.Message}";
                return Json(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error: {ex.Message}";
                return Json(new { error = ex.Message });
            }
        }


        public IActionResult Success(int id)
        {
            var data = _db.orders.Where(x => x.OrderId == id).Include(u=>u.User).Include(g=>g.Gig).ThenInclude(u=>u.User).FirstOrDefault();
            if (data != null)
            {
                data.Status = "completed";
                _db.SaveChanges();
                SetCookie("success-msg", "Order Delivered Successfully");
                PaymentMail paymentMail = new PaymentMail(
     data.User.email,
     $"Your payment for Order #{data.OrderId} has been successfully processed. The amount has been credited to {data.Gig.User.username}.",
     data.OrderId,
     data.Gig.User.username
 );

            }
            SetCookie("success-msg", "✅ Payment Successful! converted to the freelancer");
            return RedirectToAction("Payment");
        }
        public IActionResult Rejected(int id)
        {
            var data = _db.orders.Where(x => x.OrderId == id).Include(u => u.User).Include(g => g.Gig).ThenInclude(u => u.User).FirstOrDefault();
            if (data != null)
            {
                data.Status = "rejected";
                _db.SaveChanges();
                SetCookie("success-msg", "Order Delivered Successfully");
                PaymentMail paymentMail = new PaymentMail(
    data.User.email,
    $"We regret to inform you that your order #{data.OrderId} has been rejected by the admin team. " +
    $"The freelancer submitted a video that did not match the project requirements. " +
    $"As a result, your full payment has been refunded to your account.",
    data.OrderId,
    data.Gig.User.username
);


            }
            SetCookie("success-msg", "✅ Payment Successful! converted to the client");
            return RedirectToAction("Payment");
        }

        public IActionResult Cancel()
        {
            SetCookie("error-msg","❌ Payment Cancelled!");
            return RedirectToAction("Index");
        }

        public IActionResult Freelance_User()
        {
            var data = _db.registers.Where(x => x.role_id == 2).ToList();
            return View(data);
        }

        public IActionResult status_freelance(int id)
        {
            var data = _db.registers.Where(x => x.role_id == 2 && x.Id == id).FirstOrDefault();
            if (data != null) 
            {
                if(data.status == "active")
                {
                    data.status = "blocked";
                }
                else
                {
                    data.status = "active";
                }
                _db.SaveChanges();
            }
            else
            {
                SetCookie("error-msg", "null record inserted!");
            }
            return RedirectToAction("Freelance_User");
        }


        public IActionResult Job_User()
        {
            var data = _db.registers.Where(x => x.role_id == 3).ToList();
            return View(data);
        }

        public IActionResult status_Job(int id)
        {
            var data = _db.registers.Where(x => x.role_id == 3 && x.Id == id).FirstOrDefault();
            if (data != null)
            {
                if (data.status == "active")
                {
                    data.status = "blocked";
                }
                else
                {
                    data.status = "active";
                }
                _db.SaveChanges();
            }
            else
            {
                SetCookie("error-msg", "null record inserted!");
            }
            return RedirectToAction("Job_User");
        }

        public IActionResult Client_User()
        {
            var data = _db.registers.Where(x => x.role_id == 4).ToList();
            return View(data);
        }

        public IActionResult status_client(int id)
        {
            var data = _db.registers.Where(x => x.role_id == 4 && x.Id == id).FirstOrDefault();
            if (data != null)
            {
                if (data.status == "active")
                {
                    data.status = "blocked";
                }
                else
                {
                    data.status = "active";
                }
                _db.SaveChanges();
            }
            else
            {
                SetCookie("error-msg", "null record inserted!");
            }
            return RedirectToAction("Client_User");
        }

        public IActionResult Jobs_List()
        {
            var data = _db.job_Posts.Where(x=>x.status != "delete").ToList();
            return View(data);
        }
        public IActionResult del_job(int id)
        {
            var data = _db.job_Posts.Find(id);
            if (data != null)
            {
                data.status = "delete";
                _db.SaveChanges();
                SetCookie("success-msg", "record deleted");
            }
            else
            {
                SetCookie("error-msg", "null record inserted!");
            }
            return RedirectToAction("Jobs_List");
        }
        public IActionResult Gig_detail(int id)
        {
            var data = _db.gigs.Include(i=>i.GigImages).Include(p=>p.Packages).Include(f=>f.faqs).FirstOrDefault();
            if (data != null)
            {
                return View(data);
            }
            
            else
            {
                SetCookie("error-msg", "null record inserted!");
            }
            return RedirectToAction("Payment");
        }

        public IActionResult Gig_listing()
        {
            var data = _db.gigs.ToList();
            return View(data);
        }

        public IActionResult status_gig(int id)
        {
            var data = _db.gigs.Where(x => x.GigId==id).FirstOrDefault();
            if (data != null)
            {
                if (data.blocked == "")
                {
                    data.blocked = "blocked";
                }
                else
                {
                    data.blocked = "";
                }
                _db.SaveChanges();
            }
            else
            {
                SetCookie("error-msg", "null record inserted!");
            }
            return RedirectToAction("Gig_listing");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("user");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        private void SetCookie(string cookieName, string cookieValue)
        {
            CookieOptions option = new CookieOptions
            {
                Expires = DateTime.Now.AddSeconds(3) // Expires in 3 seconds
            };
            HttpContext.Response.Cookies.Append(cookieName, cookieValue, option);
        }
    }
}
