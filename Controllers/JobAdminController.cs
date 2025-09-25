using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Vision_2025__GigHire_.Models;
using Vision_2025__GigHire_.Models.Client.Authentication_Filters;
using Vision_2025__GigHire_.Models.Job_Owner;
using Vision_2025__GigHire_.Models.messageBox;

namespace Vision_2025__GigHire_.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [Job]
    public class JobAdminController : Controller
    {
        public GigHireContext _db;
        IHostEnvironment env;
        public JobAdminController(GigHireContext db, IHostEnvironment en) 
        { 
            _db = db;
            env = en;
        }
        public IActionResult Dashboard()
        {
            var job_Admin = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(job_Admin);
            int userid = (int)data.Id;

            // Applicants count
            var applicants = _db.job_Applicants
                .Include(j => j.Job_Posting)
                .ThenInclude(p => p.Profile)
                .Where(j => j.Job_Posting.Profile.User_Id == userid)
                .ToList();

            ViewData["Shortlisted"] = applicants.Count(a => a.Shortlist == "shortlist");
            ViewData["Pending"] = applicants.Count(a => a.Shortlist == "pending");
            ViewData["Rejected"] = applicants.Count(a => a.Shortlist == "rejected");

            // Job Posts count
            var jobPosts = _db.job_Posts
                .Include(p => p.Profile)
                .Where(x => x.Profile.User_Id == userid)
                .ToList();

            ViewData["Expired"] = jobPosts.Count(p => p.status == "expire");
            ViewData["Active"] = jobPosts.Count(p => p.status == "on");
            ViewData["Deleted"] = jobPosts.Count(p => p.status == "delete");

            return View();
        }



        public IActionResult Index()
        {
            var job_Admin = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(job_Admin);
            int userid = (int)data.Id;
            var model = new Job_Profile(); 
            var condition = _db.job_Profiles.Where(x=>x.User_Id == userid).FirstOrDefault();
            TempData["null_check"] = null;
            if (condition != null) 
            {
                TempData["null_check"] = true;
                model = condition;

            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(Job_Profile p, IFormFile CompanyLogo)
        {
            var job_Admin= HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(job_Admin);
            var address_validation = _db.job_Profiles.Where(x=>x.Address==p.Address).FirstOrDefault();
            if (address_validation != null) 
            {
                SetCookie("error-msg", "Address already exist");
                return RedirectToAction("Index");
            }
            if(data.Id == null)
            {
                SetCookie("error-msg", "no admin found in Job Portal");
                return RedirectToAction("Index");
            }
            if (p != null)
            {
                string logoFileName = "unknown.png";

                string uploadsFolder = Path.Combine(env.ContentRootPath, "wwwroot", "company_logos");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                if (CompanyLogo != null && CompanyLogo.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(CompanyLogo.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        CompanyLogo.CopyTo(stream);
                    }

                    logoFileName = uniqueFileName;
                }

                p.CompanyLogo = logoFileName;

                _db.job_Profiles.Add(p);
                p.User_Id = data.Id;
                _db.SaveChanges();
                SetCookie("success-msg", "profile created successfully");
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult edit_profile(Job_Profile p, IFormFile CompanyLogo)
        {
            var address_validation = _db.job_Profiles.Where(x => x.Address == p.Address).FirstOrDefault();
            if (address_validation != null)
            {
                if (address_validation.id != p.id)
                {
                    SetCookie("error-msg", "Address already exist");
                    return RedirectToAction("Index");
                }
            }
            var job_Admin = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(job_Admin);

            if (data.Id == null)
            {
                SetCookie("error-msg", "no job admin found");
                return RedirectToAction("Index");
            }
            var userid = (int)data.Id;
            var existingProfile = _db.job_Profiles.FirstOrDefault(x => x.User_Id == userid);

            if (existingProfile == null)
            {
                SetCookie("error-msg", "No profile found to edit.");
                return RedirectToAction("Index");
            }

            // Update all fields that are required
            if (!string.IsNullOrEmpty(p.FieldName)) existingProfile.FieldName = p.FieldName;
            if (!string.IsNullOrEmpty(p.CompanyName)) existingProfile.CompanyName = p.CompanyName;
            if (!string.IsNullOrEmpty(p.Address)) existingProfile.Address = p.Address;
            if (!string.IsNullOrEmpty(p.Contact)) existingProfile.Contact = p.Contact;

            // Optional fields
            if (!string.IsNullOrEmpty(p.Email)) existingProfile.Email = p.Email;
            if (!string.IsNullOrEmpty(p.Website_Link)) existingProfile.Website_Link = p.Website_Link;

            // Handle logo only if new image is uploaded
            if (CompanyLogo != null && CompanyLogo.Length > 0)
            {
                string uploadsFolder = Path.Combine(env.ContentRootPath, "wwwroot", "company_logos");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Delete old logo file (if not default)
                if (!string.IsNullOrEmpty(existingProfile.CompanyLogo) &&
                    existingProfile.CompanyLogo.ToLower() != "unknown.png")
                {
                    string oldPath = Path.Combine(uploadsFolder, existingProfile.CompanyLogo);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // Save new logo file
                string newFileName = Guid.NewGuid().ToString() + Path.GetExtension(CompanyLogo.FileName);
                string filePath = Path.Combine(uploadsFolder, newFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    CompanyLogo.CopyTo(stream);
                }

                existingProfile.CompanyLogo = newFileName;
            }

            // Just in case you want to allow status editing later
            existingProfile.status = "active";

            _db.SaveChanges();
            SetCookie("success-msg", "Profile updated successfully");
            return RedirectToAction("Index");
        }

        public IActionResult Job_Posting()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Job_Posting(Job_Posting jp, List<string> keyword , List<string> responsibility)
        {
            var job_Admin = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(job_Admin);
            var userid = (int)data.Id;
            var profile = _db.job_Profiles.FirstOrDefault(x => x.User_Id == userid);
            if (profile != null)
            {


                if (jp != null)
                {
                    // Auto-fill missing values from profile
                    jp.Contact ??= profile.Contact;
                    jp.Email ??= profile.Email;
                    jp.Address ??= profile.Address;
                    jp.Main_Location = profile.Address;
                    jp.Company_Id = profile.id;

                    _db.job_Posts.Add(jp);
                    _db.SaveChanges(); // So we get jp.Id

                    // ✅ Save keywords only if provided
                    if (keyword != null && keyword.Count > 0)
                    {
                        foreach (var k in keyword)
                        {
                            if (!string.IsNullOrWhiteSpace(k))
                            {
                                _db.job_Keywords.Add(new Job_Keyword
                                {
                                    Keyword = k.Trim(),
                                    job_id = jp.Id
                                });
                            }
                        }
                        _db.SaveChanges();
                    }

                    if (responsibility != null && responsibility.Count > 0)
                    {
                        foreach (var r in responsibility)
                        {
                            if (!string.IsNullOrWhiteSpace(r))
                            {
                                _db.job_Responsibilities.Add(new Job_Responsibilities
                                {
                                    responisbilites = r.Trim(),
                                    job_id = jp.Id
                                });
                            }
                        }
                        _db.SaveChanges();
                    }

                    SetCookie("success-msg", "Job Post SuccessFully");
                }
                else
                {
                    SetCookie("error-msg", "Null Form Inserted");
                }
            }
            else
            {
                SetCookie("error-msg", "Please Coomplete your profile first");
            }

            return RedirectToAction("Job_Posting");
        }

        public IActionResult Job_listing()
        {
            var job_Admin = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(job_Admin);
            var userid = (int)data.Id;
            var profile = _db.job_Profiles.FirstOrDefault(x => x.User_Id == userid);

            var jobs = _db.job_Posts.Where(x=>x.Company_Id==profile.id && x.status != "delete").ToList();
            return View(jobs);
        }

        public IActionResult Job_Candidates(int id)
        {
            if(id == null)
            {
                return RedirectToAction("Job_listing");
            }
            
            var candidates = _db.job_Applicants.Include(x => x.user).Include(y=>y.Job_Posting).Where(y => y.JobPosting_Id == id && y.Shortlist != "shortlist").ToList();
            return View(candidates);
        }

        public IActionResult Shortlisted_Candidates(int id)
        {
            if (id == null)
            {
                return RedirectToAction("Job_listing");
            }
            var candidates = _db.job_Applicants.Include(x => x.user).Where(y => y.JobPosting_Id == id && y.Shortlist == "shortlist").ToList();
            return View(candidates);
        }

        public IActionResult Delete_Job(int id)
        {
            if (id == null)
            {
                return RedirectToAction("Job_listing");
            }
            var job = _db.job_Posts.Where(x=>x.Id==id).FirstOrDefault();
            job.status = "delete";
            _db.SaveChanges();
            SetCookie("success-msg", "Job Deleted successfully");
            return RedirectToAction("Job_listing");
        }

        public IActionResult Expire_Job(int id)
        {
            if (id == null)
            {
                return RedirectToAction("Job_listing");
            }
            var job = _db.job_Posts.Where(x => x.Id == id).FirstOrDefault();
            job.status = "expire";
            _db.SaveChanges();
            SetCookie("success-msg", "Job Expired successfully");
            return RedirectToAction("Job_listing");
        }

        public IActionResult Shortlist(int id)
        {
            var candidate = _db.job_Applicants.Where(x=>x.Id==id).FirstOrDefault();
            candidate.Shortlist = "shortlist";
            _db.SaveChanges();
            SetCookie("success-msg", "candidate shortlisted successfully");
            return RedirectToAction("Job_Candidates" , new {id = candidate.JobPosting_Id});
        }

        public IActionResult Rejected(int id)
        {
            var candidate = _db.job_Applicants.Where(x => x.Id == id).FirstOrDefault();
            candidate.Shortlist = "rejected";
            _db.SaveChanges();
            SetCookie("success-msg", "candidate rejected successfully");
            return RedirectToAction("Job_Candidates", new { id = candidate.JobPosting_Id });
        }

        [HttpGet]
        public ActionResult ChatBox(int receiverId = 0)
        {
            var client = HttpContext.Session.GetString("user");
            if (client == null)
                return RedirectToAction("Login", "Auth"); // Session expired

            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int userid = (int)data.Id;

            var job_profile = _db.job_Profiles.FirstOrDefault(x => x.User_Id == userid);
            if (job_profile == null)
            {
                SetCookie("error-msg", "Job profile not found.");
                return RedirectToAction("Dashboard", "JobAdmin"); // Or any default route
            }

            // Step 1: Get all unique conversations
            var conversations = _db.chatMessages
                .Where(x => x.SenderId == job_profile.id || x.ReceiverId == job_profile.id)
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
                .Select(m => m.SenderId == job_profile.id ? m.ReceiverId : m.SenderId)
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
                        (m.SenderId == job_profile.id && m.ReceiverId == receiverId) ||
                        (m.SenderId == receiverId && m.ReceiverId == job_profile.id))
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

            ViewBag.SenderId = job_profile.id;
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

            var job_profile = _db.job_Profiles.FirstOrDefault(x => x.User_Id == userid);
            if (job_profile == null) return BadRequest();

            var messages = _db.chatMessages
                .Where(m =>
                    (m.SenderId == job_profile.id && m.ReceiverId == receiverId) ||
                    (m.SenderId == receiverId && m.ReceiverId == job_profile.id))
                .OrderBy(m => m.SentAt)
                .ToList();

            // ✅ Seen update
            var unseen = messages
                .Where(m => m.ReceiverId == job_profile.id && m.seen == "unseen")
                .ToList();

            foreach (var msg in unseen)
                msg.seen = "seen";

            _db.SaveChanges();

            ViewBag.SenderId = job_profile.id;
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

        [HttpPost]
        public IActionResult SendBulkMessage(List<int> userIds, string message)
        {
            var client = HttpContext.Session.GetString("user");
            if (client == null) return Unauthorized();

            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int userid = (int)data.Id;
            var profile = _db.job_Profiles.Where(x=>x.User_Id==userid).FirstOrDefault();
            foreach (var id in userIds)
            {
                _db.chatMessages.Add(new ChatMessage
                {
                    SenderId = profile.id,
                    ReceiverId = id,
                    MessageText = message,
                    SentAt = DateTime.Now,
                    seen = "unseen"
                });
            }

            _db.SaveChanges();
            SetCookie("success-msg", "msg send successfully");
            return RedirectToAction("Job_listing");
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
