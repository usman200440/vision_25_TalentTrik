using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Stripe;
using Vision_2025__GigHire_.Models;
using Vision_2025__GigHire_.Models.Client.Authentication_Filters;
using Vision_2025__GigHire_.Models.Freelance_Owner;
using Vision_2025__GigHire_.Models.Mails;
using Vision_2025__GigHire_.Models.messageBox;

namespace Vision_2025__GigHire_.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [Freelance]
    public class FreelanceController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<FreelanceController> _logger;
        private readonly HttpClient _httpClient;
        public GigHireContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly string _secretKey;
        private readonly string _publishableKey;
        private readonly string _defaultkey;
        public FreelanceController(ILogger<FreelanceController> logger, IHttpClientFactory httpClientFactory, GigHireContext db, IWebHostEnvironment env, IConfiguration config)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
            _db = db;
            _env = env;

            _secretKey = config["Stripe:SecretKey"]; // sk_test_xxx
            _publishableKey = config["Stripe:PublishableKey"]; // pk_test_xxx
            _defaultkey = config["Stripe:DefaultAccountId"];
            StripeConfiguration.ApiKey = _secretKey;
        }

        public IActionResult Index()
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;
            var data2 = _db.registers.Where(x => x.Id == userid).FirstOrDefault();
            // Seller ke saare gigs + order stats calculate
            var gigs = _db.gigs
                .Include(g => g.Orders)
                .Where(g => g.SellerId == userid && g.blocked != "blocked")
                .Select(g => new
                {
                    g.GigId,
                    g.Title,

                    TotalOrders = g.Orders.Count(),

                    PendingOrders = g.Orders.Count(o => o.Status.ToLower() == "pending" || o.Status.ToLower() == "satisfied"),
                    CompletedOrders = g.Orders.Count(o => o.Status.ToLower() == "completed"),
                    RejectedOrders = g.Orders.Count(o => o.Status.ToLower() == "rejected"),
                    checkingOrders = g.Orders.Count(o => o.Status.ToLower() == "client_checking"),

                    // ✅ Completed orders ka total amount ka 10% deduct karke sum
                    CompletedAmountAfterCut = g.Orders
                        .Where(o => o.Status.ToLower() == "completed")
                        .Sum(o => o.Amount) * 0.90m,  // 10% cut

                    // ✅ Rejected orders ka total amount
                    RejectedAmount = g.Orders
                        .Where(o => o.Status.ToLower() == "rejected")
                        .Sum(o => o.Amount)
                })
                .ToList();

            ViewBag.username = data2.username;
            ViewBag.email = data2.email;
            return View(gigs);
        }


        public IActionResult GigCreate()
        {
            return View();
        }

        [HttpPost]

        public IActionResult GigCreate(CombineModel cm, List<IFormFile> GigImages)
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;
            var payment = _db.payment.Where(x=>x.user_id  == userid).FirstOrDefault();
            if (payment != null)
            {
                if (cm != null)
                {
                    if (GigImages != null && GigImages.Count > 0)
                    {
                        // Save Gig First
                        cm.gig.SellerId = userid;
                        cm.gig.CreatedAt = DateTime.Now;
                        cm.gig.blocked = "";
                        _db.gigs.Add(cm.gig);
                        _db.SaveChanges();

                        // Save Packages
                        foreach (var p in cm.Packages)
                        {
                            p.GigId = cm.gig.GigId;
                            _db.gigPackages.Add(p);
                            _db.SaveChanges();
                        }

                        // Save FAQs
                        foreach (var f in cm.Faq)
                        {
                            f.GigId = cm.gig.GigId;
                            _db.faqs.Add(f);
                            _db.SaveChanges();
                        }

                        // Save Images
                        string wwwPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                        string uploadPath = Path.Combine(wwwPath, "GigImages");

                        // Agar folder nahi bana to create karlo
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        foreach (var img in GigImages)
                        {
                            if (img != null && img.Length > 0)
                            {
                                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(img.FileName);
                                string filePath = Path.Combine(uploadPath, fileName);

                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    img.CopyTo(stream);
                                }

                                // Save Image Info in DB (assuming GigImage table hai)
                                var gigImage = new GigImage
                                {
                                    GigId = cm.gig.GigId,
                                    ImageUrl = "/GigImages/" + fileName, // relative path

                                };

                                _db.gigImages.Add(gigImage);
                                _db.SaveChanges();
                            }
                        }
                        SetCookie("success-msg", "Gig Created Successfully!");
                    }
                    else
                    {
                        SetCookie("error-msg", "Null Images Inserted!");
                    }
                }
                else
                {
                    SetCookie("error-msg", "Invalid Data!");
                }
            }
            else
            {
                SetCookie("info-msg", "Registered Payment First!");
                return RedirectToAction("Payment");
            }

            return RedirectToAction("GigCreate");
        }

        public IActionResult Payment()
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;
            var payment = _db.payment.Where(payment => payment.user_id == userid).FirstOrDefault();
            ViewBag.PublishableKey = _publishableKey;
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ValidateDeveloperAccount([FromBody] DeveloperCheckRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.DeveloperAccountId))
                {
                    return Json(new { success = false, message = "❌ Developer Account ID is required!" });
                }

                var accountService = new Stripe.AccountService();
                var account = accountService.Get(request.DeveloperAccountId);

                if (account != null && account.Id.StartsWith("acct_"))
                {
                    var freelancer = HttpContext.Session.GetString("user");
                    var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
                    var userid = (int)data.Id;
                    var _data = _db.payment.Where(x => x.Account_Id == request.DeveloperAccountId || x.user_id==userid).FirstOrDefault();

                    if (_data != null) 
                    {
                        return Json(new { success = false, message = "Account Already registered" });
                    }
                    Payment pay = new Payment()
                    {
                        user_id = userid,
                        Account_Id = request.DeveloperAccountId,
                    };
                    _db.payment.Add(pay);
                    _db.SaveChanges();
                    var redirectUrl = Url.Action("Payment", "Freelance");
                    return Json(new
                    {
                        success = true,
                        message = $"✅ Account {account.Id} is valid.",
                        redirectUrl = redirectUrl
                    });
                }

                return Json(new { success = false, message = "❌ Invalid Developer Account ID." });
            }
            catch (StripeException)
            {
                return Json(new { success = false, message = "❌ Stripe Error: Invalid or missing account." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "❌ Internal Server Error: " + ex.Message });
            }
        }

        public class DeveloperCheckRequest
        {
            public string DeveloperAccountId { get; set; }
        }


        public IActionResult Stats()
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;

            // Seller ke saare gigs + orders laa rahe hain
            var gigs = _db.gigs
                .Include(g => g.Orders)
                .Where(g => g.SellerId == userid && g.blocked != "blocked")
                .Select(g => new
                {
                    g.GigId,
                    g.Title,
                    TotalOrders = g.Orders.Count(),
                    PendingOrders = g.Orders.Count(o => o.Status.ToLower() == "pending" || o.Status.ToLower() == "satisfied"),
                    CompletedOrders = g.Orders.Count(o => o.Status.ToLower() == "completed"),
                    RejectedOrders = g.Orders.Count(o => o.Status.ToLower() == "rejected"),
                    checkingOrders = g.Orders.Count(o => o.Status.ToLower() == "client_checking")
                })
                .ToList();

            return View(gigs);
        }

        public IActionResult ManageGigs()
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;

            // Seller ke saare gigs + orders laa rahe hain
            var gigs = _db.gigs
                .Include(g => g.Orders)
                .Include(p => p.Packages)
                .Include(p=>p.faqs)
                .Include(i=>i.GigImages)
                .ToList();

            return View(gigs);
        }

        public IActionResult M_image(int id)
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;

            var _gigimage = _db.gigImages.Where(x=>x.GigId == id).ToList();
            if(_gigimage.Count > 0)
            {
                return View(_gigimage);
            }
            else
            {
                SetCookie("error-msg", "images not found");
                return RedirectToAction("ManageGigs");
            }
            
        }
        [HttpPost]
        public async Task<IActionResult> M_image(List<GigImageUpdateVM> UpdatedImages)
        {
            if (UpdatedImages == null || UpdatedImages.Count == 0)
                return Json(new { success = false, message = "No images provided." });

            foreach (var item in UpdatedImages)
            {
                if (item.File != null)
                {
                    var gigImage = await _db.gigImages.FindAsync(item.Id);
                    if (gigImage != null)
                    {
                        // Save file
                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(item.File.FileName)}";
                        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/GigImages");

                        if (!Directory.Exists(uploadPath))
                            Directory.CreateDirectory(uploadPath);

                        var filePath = Path.Combine(uploadPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await item.File.CopyToAsync(stream);
                        }

                        gigImage.ImageUrl = "/GigImages/" + fileName;
                        _db.gigImages.Update(gigImage);
                    }
                }
            }

            await _db.SaveChangesAsync();
            SetCookie("success-msg", "Images Updated");
            return RedirectToAction("ManageGigs");
        }

        public class GigImageUpdateVM
        {
            public int Id { get; set; }   // Image ID
            public IFormFile File { get; set; } // New Image File
        }

        public IActionResult M_package(int id)
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;

            var _gigpackages = _db.gigPackages.Where(x => x.GigId == id).ToList();
            if (_gigpackages.Count > 0)
            {
                return View(_gigpackages);
            }
            else
            {
                SetCookie("error-msg", "Packages not found");
                return RedirectToAction("ManageGigs");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePackages(List<GigPackage> Packages)
        {
            if (Packages == null || !Packages.Any())
                return BadRequest();

            foreach (var pkg in Packages)
            {
                var existing = await _db.gigPackages.FindAsync(pkg.PackageId);
                if (existing != null)
                {
                    existing.DeliveryDays = pkg.DeliveryDays;
                    existing.Revision = pkg.Revision;
                    existing.Price = pkg.Price;
                    existing.Features = pkg.Features;

                    _db.gigPackages.Update(existing);
                }
            }

            await _db.SaveChangesAsync();
            SetCookie("success-msg","Packages updated successfully!");
            return RedirectToAction("M_package");
        }

        public IActionResult M_faq(int id)
        {
            var freelancer = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(freelancer);
            var userid = (int)data.Id;

            var faqs = _db.faqs.Where(x => x.GigId == id).ToList();
            ViewBag.GigId = id; // CSHTML me hidden field ke liye

   
                return View(faqs);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFaqs(List<Faq> Faq, int GigId)
        {
            if (GigId == 0)
                return RedirectToAction("ManageGigs");

            // Delete old FAQs
            var oldFaqs = _db.faqs.Where(f => f.GigId == GigId);
            _db.faqs.RemoveRange(oldFaqs);

            // Add new FAQs
            if (Faq != null && Faq.Any())
            {
                foreach (var f in Faq)
                {
                    f.GigId = GigId;
                    _db.faqs.Add(f);
                }
            }

            await _db.SaveChangesAsync();
            SetCookie("success-msg", "FAQs updated successfully!");
            return RedirectToAction("ManageGigs");
        }

        public IActionResult M_action(int id)
        {
            var data = _db.gigs.Where(x => x.GigId == id).FirstOrDefault();
            if (data.blocked != "blocked")
            {
                if (data.IsActive != true)
                {
                    SetCookie("success-msg", "Gig Active successfully");
                    data.IsActive = true;
                }
                else
                {
                    SetCookie("success-msg", "Gig Disabled successfully");
                    data.IsActive = false;
                }
                _db.SaveChanges();
            }
            else
            {
                SetCookie("error-msg", "Gig Blocked");
            }
            
            return RedirectToAction("ManageGigs");
        }


        [HttpGet]
        public ActionResult ChatBox(int receiverId = 0)
        {
            var client = HttpContext.Session.GetString("user");
            if (client == null)
                return RedirectToAction("Login", "Auth"); // Session expired

            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int userid = (int)data.Id;

            var Freelancer = _db.registers.Where(x=>x.Id==userid).FirstOrDefault();
            if (Freelancer == null)
            {
                SetCookie("error-msg", "Job profile not found.");
                return RedirectToAction("Dashboard", "Freelance"); // Or any default route
            }

            // Step 1: Get all unique conversations
            var conversations = _db.chatMessages
                .Where(x => x.SenderId == Freelancer.Id || x.ReceiverId == Freelancer.Id)
                .AsEnumerable()
                .GroupBy(x => new
                {
                    User1 = Math.Min(x.SenderId, x.ReceiverId),
                    User2 = Math.Max(x.SenderId, x.ReceiverId)
                })
                .Select(g => g.OrderByDescending(m => m.SentAt).FirstOrDefault())
                .ToList();

            // Step 2: Get list of candidates
            var otherUserIds = conversations
                .Select(m => m.SenderId == Freelancer.Id ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToList();

            var candidateList = _db.registers
                .Where(x => otherUserIds.Contains(x.Id))
                .ToList();

            // ✅ Safe fallback if no candidate clicked yet
            List<ChatMessage> messages = new List<ChatMessage>();

            if (receiverId != 0)
            {
                // Prevent self-chat
                if (userid == receiverId)
                {
                    SetCookie("error-msg", "Don't send a message to yourself.");
                    return RedirectToAction("ChatBox");
                }

                // Fetch chat
                messages = _db.chatMessages
                    .Where(m =>
                        (m.SenderId == Freelancer.Id && m.ReceiverId == receiverId) ||
                        (m.SenderId == receiverId && m.ReceiverId == Freelancer.Id))
                    .OrderBy(m => m.SentAt)
                    .ToList();

                // Mark unseen as seen
                var unseenMsgs = messages
                    .Where(m => m.ReceiverId == userid && m.seen == "unseen")
                    .ToList();

                foreach (var msg in unseenMsgs)
                    msg.seen = "seen";

                _db.SaveChanges();
            }

            ViewBag.SenderId = Freelancer.Id;
            ViewBag.ReceiverId = receiverId;
            ViewBag.ActiveCompanyId = receiverId;
            TempData["candidate"] = candidateList;

            return View(messages); // Empty if no receiver selected
        }

        [HttpGet]
        public IActionResult ChatBoxPartial(int receiverId)
        {
            var client = HttpContext.Session.GetString("user");
            if (client == null) return Unauthorized();

            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int userid = (int)data.Id;

            var Freelancer = _db.registers.Where(x => x.Id == userid).FirstOrDefault();
            if (Freelancer == null) return BadRequest();

            var messages = _db.chatMessages
                .Where(m =>
                    (m.SenderId == Freelancer.Id && m.ReceiverId == receiverId) ||
                    (m.SenderId == receiverId && m.ReceiverId == Freelancer.Id))
                .OrderBy(m => m.SentAt)
                .ToList();

            // ✅ Seen update
            var unseen = messages
                .Where(m => m.ReceiverId == Freelancer.Id && m.seen == "unseen")
                .ToList();

            foreach (var msg in unseen)
                msg.seen = "seen";

            _db.SaveChanges();

            ViewBag.SenderId = Freelancer.Id;
            return PartialView("ChatBoxPartial", messages);
        }


        [HttpPost]
        public async Task<ActionResult> Send(int senderId, int receiverId, string message)
        {
            _db.chatMessages.Add(new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                MessageText = message,
                SentAt = DateTime.Now,
                seen = "unseen"
            });
            _db.SaveChanges();

            var pusher = new PusherService();
            await pusher.SendMessage(receiverId, senderId, message);

            return RedirectToAction("ChatBox", new { receiverId = receiverId });
        }

        [HttpPost]
        public IActionResult MarkMessagesAsSeen(int senderId, int receiverId)
        {
            var unseenMessages = _db.chatMessages
                .Where(m => m.SenderId == senderId && m.ReceiverId == receiverId && m.seen == "unseen")
                .ToList();

            foreach (var msg in unseenMessages)
                msg.seen = "seen";

            _db.SaveChanges();
            return Ok();
        }

        public IActionResult Order()
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int userid = (int)data.Id;
            var orderdata = _db.orders.Include(g=>g.Gig).Include(u=>u.User).Where(x=>x.Gig.SellerId == userid && x.Status == "pending").ToList();

            return View(orderdata);
        }

        public IActionResult UploadFiles(int id)
        {
            ViewBag.orderid = id;
            return View();
        }

        [HttpPost]
        public IActionResult UploadFiles(int Id, IFormFile RarZipFile, IFormFile VideoFile)
        {
            if (RarZipFile == null || VideoFile == null)
            {
                TempData["Error"] = "Please upload both files.";
                return RedirectToAction("Order");
            }

            // Folder to save files
            string uploadFolder = Path.Combine(_env.WebRootPath, "Freelance_uploads");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            // Generate unique names
            string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff"); // Unique timestamp
            string rarExtension = Path.GetExtension(RarZipFile.FileName);
            string mp4Extension = Path.GetExtension(VideoFile.FileName);

            string rarFileName = $"TalentTrik_{timeStamp}{rarExtension}";
            string mp4FileName = $"TalentTrik_{timeStamp}{mp4Extension}";

            // Save RAR/ZIP
            string rarPath = Path.Combine(uploadFolder, rarFileName);
            using (var stream = new FileStream(rarPath, FileMode.Create))
            {
                RarZipFile.CopyTo(stream);
            }

            // Save MP4
            string mp4Path = Path.Combine(uploadFolder, mp4FileName);
            using (var stream = new FileStream(mp4Path, FileMode.Create))
            {
                VideoFile.CopyTo(stream);
            }

            // Save to database
            Orderitem item = new Orderitem
            {
                order_id = Id,
                Rar_Url = "/Freelance_uploads/" + rarFileName,
                mp4_Url = "/Freelance_uploads/" + mp4FileName
            };

            var order_status = _db.orders.Include(u => u.User).Where(x => x.OrderId == Id).FirstOrDefault();
            if (order_status != null)
            {
                order_status.Status = "client_checking";
            }

            Freelance_Sendmsg msg = new Freelance_Sendmsg(order_status.User.email);
            _db.ordersitem.Add(item);
            _db.SaveChanges();

            SetCookie("success-msg", "Files uploaded successfully!");
            return RedirectToAction("Order");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Remove("user");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Client");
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
