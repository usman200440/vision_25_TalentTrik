using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using Vision_2025__GigHire_.Models.Authentication_Filters;
using DocumentFormat.OpenXml.Packaging;
using UglyToad.PdfPig;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Vision_2025__GigHire_.Models.Client;
using Vision_2025__GigHire_.Models;
using Microsoft.EntityFrameworkCore;
using Vision_2025__GigHire_.Models.Job_Owner;
using DocumentFormat.OpenXml.Spreadsheet;
using Vision_2025__GigHire_.Models.Mails;
using Vision_2025__GigHire_.Models.messageBox;
using Vision_2025__GigHire_.Models.AiModels;
using Microsoft.AspNetCore.Components.Forms;
using Vision_2025__GigHire_.Models.Job_Owner.filters;
using Vision_2025__GigHire_.Migrations;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;
using DocumentFormat.OpenXml.ExtendedProperties;
using Vision_2025__GigHire_.Models.Client.Authentication_Filters;
using PusherServer;
using Stripe;
using Stripe.Checkout;
using Vision_2025__GigHire_.Models.Freelance_Owner;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Vision_2025__GigHire_.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [Client]
    [JobexpiryFilter]
    [JobBlocked]
    public class ClientController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ClientController> _logger;
        private readonly HttpClient _httpClient;
        public GigHireContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly string _secretKey;
        private readonly string _publishableKey;
        private readonly string _defaultkey;
        public ClientController(ILogger<ClientController> logger , IHttpClientFactory httpClientFactory , GigHireContext db , IWebHostEnvironment env , IConfiguration config)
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
            return View();
        }
        public IActionResult Chatbot()
        {
            return View();
        }
        public IActionResult ResumeAnalyzer()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResumeAnalyzer(IFormFile resumeFile)
        {
            if (resumeFile == null || resumeFile.Length == 0)
            {
                ViewBag.Analysis = "❌ Please upload a valid PDF or DOCX file.";
                return View();
            }

            string resumeText = await ExtractTextAsync(resumeFile);
            if (string.IsNullOrWhiteSpace(resumeText))
            {
                ViewBag.Analysis = "❌ Could not extract text from the uploaded file.";
                return View();
            }

            if (resumeText.Length > 12000)
            {
                resumeText = resumeText.Substring(0, 12000);
            }

            _logger.LogInformation("✅ Extracted resume text. Length: {length}", resumeText.Length);

            string prompt = $@"
You are a professional Resume Analyzer.

---

🛑 Step 1: Check if the uploaded document is a valid resume.

A valid resume should include **at least one** of the following typical headings or recognizable patterns:
'Education', 'Experience', 'Work Experience', 'Projects', 'Skills', 'Technical Skills', 'Certifications', 'Objective', 'Summary', 'Professional Summary'.

➡️ If **none** of these are present, or the content does not appear to resemble a resume, respond ONLY with:
❌ This does not appear to be a resume.

⚠️ In that case, do NOT return grammar issues, suggestions, job tags, or errors.

---

✅ Step 2: If the document is a valid resume, respond using this **strict format only** — and nothing else:

Grammar or Formatting Mistakes:
<Critically review the document and list **all** grammar, spelling, punctuation, and formatting mistakes — even minor ones. Be strict. If absolutely none are found, write 'None'.>

Suggestions for Improvement:
<Give clear, specific, and measurable suggestions to improve the resume. Focus on formatting, consistency, structure, language, and overall quality. Avoid generic advice. If none, write 'None'.>

Relevant Job Tags:
<Analyze the **entire resume** carefully — including education, experience, projects, and skills — and infer the **main professional field or domain** of the candidate (e.g., Software Engineering, Graphic Design, Accounting, HR, Data Science, etc.).

Then, return a **clean, comma-separated list** of **only realistic, standard, and relevant job titles** for that specific domain.

Rules:
- Do NOT include headings, soft skills, generic phrases, or stopwords (like 'and', 'good knowledge', 'basic').
- Combine broken or spaced-out titles into standard ones. For example: 'Web' + 'Developer' + 'Full' + 'Stack' → 'Full Stack Web Developer'.
- Only return **actual job roles** clearly supported by resume content.
- Do NOT assume unrelated fields if content doesn’t support it.
- Do NOT repeat or add extra headings like 'Relevant:', 'Jobs:', etc.
- Avoid duplicates or partial titles.
- If no job roles are validly detected, write 'None'.>

Errors:
<If any suspicious issues are detected — like conflicting dates, duplicate sections, or unclear roles — mention them here. If none, write 'None'.>

Here is the document:
{resumeText}
";


            string result;

            try
            {
                Ai ai = new Ai();
                result = await ai.CallGroqAsync(prompt,_httpClient,_logger);
            }
            catch (TaskCanceledException)
            {
                result = "❌ Request timed out. Please try again later.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Groq");
                result = $"❌ An unexpected error occurred:\n{ex.Message}";
            }

            if (string.IsNullOrWhiteSpace(result))
            {
                result = "❌ No response received from the model.";
            }

            ViewBag.Analysis = result;
            return View();
        }

        public IActionResult CreateResume()
        {
            var template = _db.resumeTemplates.Where(x=>x.status=="active").ToList();
            TempData["template"] = template;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> GenerateResume(ResumeModel model, string SelectedTemplate)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                var apiKey = "hmPDphhnoNbouq7hSEVW"; // Your actual PDFMonkey API key
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                var payload = new
                {
                    document = new
                    {
                        document_template_id = SelectedTemplate,
                        payload = new
                        {
                            full_name = model.FullName,
                            email = model.Email,
                            phone = model.Phone,
                            linked_in_link = model.LinkedIn_Link,
                            objective = model.Objective,
                            about = model.About,
                            skills = model.Skills,
                            technical_skills = model.TechnicalSkills,
                            education = model.Education,
                            experience = model.Experience,
                            projects = model.Projects?.Select(p => new
                            {
                                project_name = p.ProjectName,
                                github_link = p.GitHubLink,
                                description = p.Description
                            }).ToList()
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://api.pdfmonkey.io/api/v1/documents", content);
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return BadRequest("PDFMonkey API Error:\n" + result);

                dynamic data = JsonConvert.DeserializeObject(result);
                string documentId = data.document.id;

                return RedirectToAction("CheckResumeStatus", new { id = documentId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Server Error: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckResumeStatus(string id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiKey = "hmPDphhnoNbouq7hSEVW";
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                var response = await client.GetAsync($"https://api.pdfmonkey.io/api/v1/documents/{id}");
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return BadRequest("Failed to fetch status:\n" + result);

                dynamic data = JsonConvert.DeserializeObject(result);
                string status = data.document.status;
                string preview = data.document.preview_url;
                string download = data.document.download_url;

                // Extract raw PDF URL from preview
                string fallbackDownloadUrl = null;
                if (!string.IsNullOrEmpty(preview))
                {
                    var decodedPreview = System.Web.HttpUtility.UrlDecode(preview);
                    var parts = decodedPreview.Split("file=");
                    if (parts.Length == 2)
                        fallbackDownloadUrl = parts[1] + "#zoom=page-fit";
                }

                ViewBag.Status = status;
                ViewBag.PreviewUrl = preview;
                ViewBag.DownloadUrl = download;
                ViewBag.FallbackDownloadUrl = fallbackDownloadUrl;
                ViewBag.DocumentId = id;

                return View();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error checking status: " + ex.Message);
            }
        }

        private async Task<string> ExtractTextAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();

            if (file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                return ExtractTextFromPdf(stream);

            if (file.FileName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
                return ExtractTextFromDocx(stream);

            return null;
        }

        private string ExtractTextFromPdf(Stream stream)
        {
            using var document = PdfDocument.Open(stream);
            var sb = new StringBuilder();

            foreach (var page in document.GetPages())
            {
                var text = page.Text?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    sb.AppendLine(text);
                }
            }

            return sb.ToString().Trim();
        }

        private string ExtractTextFromDocx(Stream stream)
        {
            using var wordDoc = WordprocessingDocument.Open(stream, false);
            var body = wordDoc.MainDocumentPart?.Document?.Body;

            if (body == null)
                return null;

            var sb = new StringBuilder();

            foreach (var para in body.Descendants<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
            {
                var line = para.InnerText?.Trim();
                if (!string.IsNullOrEmpty(line))
                    sb.AppendLine(line);
            }

            return sb.ToString().Trim();
        }

        [HttpPost]
        public IActionResult Preselected_job(string FieldName)
        {
            if(FieldName == null)
            {
                SetCookie("error-msg", "Null field Inserted");
                return RedirectToAction("Job");
            }
            var fields = FieldName?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            foreach (var f in fields)
            {
                Prefields prefields = new Prefields() 
                {
                    Name = f,
                    Userid = userid,
                };
                _db.prefields.Add(prefields);
                _db.SaveChanges();
            }
            SetCookie("success-msg", "field Inserted");

            return RedirectToAction("Job");
        }


        public async Task<IActionResult> Job(string keyword, string company, string city , int minimum, int maximum, string gender , string jobType)
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;

            var blockedJobIds = _db.reports
                                   .Where(x => x.user_id == userid)
                                   .Select(x => x.job_id)
                                   .Distinct()
                                   .ToList();

            var jobQuery = _db.job_Posts
                              .Include(j => j.Profile)
                              .Include(j => j.job_Keywords)
                              .Where(j => j.status != "delete" &&
                                          j.status != "expire" &&
                                          !blockedJobIds.Contains(j.Id));


            TempData["prefield"] = false;

            // ✅ Fetch user's saved prefields
            var prefields = _db.prefields.Where(x => x.Userid == userid).ToList();
            TempData["prefield"] = prefields.Any() ? "true" : "false";

            // ✅ Prepare combined input for AI prompt
            // ✅ Extract prefield names
            var prefieldNames = prefields
                                .Where(p => !string.IsNullOrWhiteSpace(p.Name))
                                .Select(p => p.Name.Trim())
                                .Distinct()
                                .ToList();
            string prefieldname = string.Join(", ", prefieldNames);
            // ✅ Final input for AI
            string finalPromptInput = !string.IsNullOrWhiteSpace(keyword)
                ? keyword
                : string.Join(", ", prefieldname);



            string prompt = $@"
You are a highly intelligent AI trained in job market analysis and keyword expansion.

Your task is to generate a rich, exhaustive, and context-aware list of job-related terms from the given input(s), which may include:
- Career fields (e.g., Information Technology, Marketing, Engineering)
- Job titles (e.g., Developer, Analyst)
- Abbreviations or incomplete terms (e.g., 'ai', 'net', 'mgmt')

🔍 What you must do:
- Correct any typos or vague inputs
- Expand to related job roles, titles, tools, technologies, platforms, skills, and departments
- Explore synonyms and cross-domain matches
- Ensure output covers both broad and specific job keywords

🧠 Your intelligence:
- Think like a job seeker and recruiter
- Consider modern, trending, and in-demand technologies or positions
- If the input is a field like “Information Technology”, generate frontend/backend/devops/mobile/cloud/data-related terms too

✅ Format:
- Begin with the exact original input(s)
- Then list **at least 50 unique and relevant terms**
- Use **comma-separated values**
- Do NOT include bullet points, numbers, headings, explanations, or quotes

📌 INPUT:
{finalPromptInput}
";


            List<string> keywordList = new();

            try
            {
                Ai ai = new Ai();
                string aiResponse = await ai.CallGroqjobAsync(prompt, _httpClient, _logger);

                keywordList = aiResponse.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(k => k.Trim().ToLower())
                                        .Where(k => !string.IsNullOrWhiteSpace(k))
                                        .Distinct()
                                        .ToList();
            }
            catch
            {
                // fallback: use raw input terms only
                keywordList = finalPromptInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                           .Select(k => k.Trim().ToLower())
                                           .Where(k => !string.IsNullOrWhiteSpace(k))
                                           .Distinct()
                                           .ToList();
            }

            // ✅ Filtering
            var jobs = jobQuery.AsEnumerable();


            if (!string.IsNullOrWhiteSpace(keyword))
            {
                jobs = jobs.Where(j => j.job_Keywords.Any(k =>
                             keywordList.Any(inputKeyword =>
                                 k.Keyword != null && k.Keyword.ToLower().Contains(inputKeyword))));
            }

            if (!string.IsNullOrWhiteSpace(company))
            {
                jobs = jobs.Where(j => j.Profile.CompanyName != null &&
                                       j.Profile.CompanyName.ToLower().Contains(company.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                jobs = jobs.Where(j => j.City != null &&
                                       j.City.ToLower().Contains(city.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(gender))
            {
                jobs = jobs.Where(j => j.Gender != null &&
                                       j.Gender.ToLower().Contains(gender.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(jobType))
            {
                jobs = jobs.Where(j => j.JobType != null &&
                                       j.JobType.ToLower().Contains(jobType.ToLower()));
            }

            if (minimum > 0 && maximum > 0)
            {
                jobs = jobs.Where(j => (j.Salary >= minimum && j.Salary <= maximum));
            }


            if (string.IsNullOrWhiteSpace(keyword) && prefieldNames.Any())
            {
                var filteredJobs = jobs.Where(j => j.job_Keywords.Any(k =>
                                        keywordList.Any(inputKeyword =>
                                            k.Keyword != null && k.Keyword.ToLower().Contains(inputKeyword))))
                                       .ToList();

                if (filteredJobs.Any()) // ✅ Only update if something found
                {
                    jobs = filteredJobs;
                }
            }



            // ✅ Final list sorted by latest
            var finalJobs = jobs.OrderByDescending(j => j.PostedOn).ToList();

            TempData["jobs"] = finalJobs;

            // ✅ Saved Jobs
            var savedJobIds = _db.save_Jobs
                                 .Include(x => x.job)
                                 .Where(x => x.userid == userid && x.job.status != "delete" && x.job.status != "expire" && !blockedJobIds.Contains(x.job_id))
                                 .Select(x => x.job_id)
                                 .ToList();


            var savedJobs = _db.job_Posts
                               .Include(j => j.Profile)
                               .Where(j => savedJobIds.Contains(j.Id))
                               .ToList();

            TempData["savedJobs"] = savedJobs;

            return View();
        }




        public IActionResult save_job(int id)
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;

            var deleted_job = _db.job_Posts.Where(x => x.Id == id).FirstOrDefault();
            if(deleted_job.status == "delete")
            {
                return RedirectToAction("job");
            }
            bool alreadySaved = _db.save_Jobs.Any(x => x.userid == userid && x.job_id == id);

            if (alreadySaved)
            {
                SetCookie("info-msg", "Job already saved");
            }
            else
            {
                Save_Jobs job = new Save_Jobs()
                {
                    job_id = id,
                    userid = userid
                };
                _db.save_Jobs.Add(job);
                _db.SaveChanges();
                SetCookie("success-msg", "Job saved successfully");
            }

            return RedirectToAction("job");
        }

        public IActionResult delete_save_job(int id)
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;

            // ✅ Check if already saved
            var jobdata  = _db.save_Jobs.Where(x => x.userid == userid && x.job_id == id).FirstOrDefault();

            if (jobdata != null)
            {
                _db.save_Jobs.Remove(jobdata);
                _db.SaveChanges();
                SetCookie("success-msg", "Job Unsaved successfully");
            }
            return RedirectToAction("job");
        }

        [HttpPost]
        public IActionResult Report(string reason , int id)
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            Reports re = new Reports()
            {
                job_id = id,
                user_id = userid,
                Name = reason
            };

            _db.reports.Add(re);
            _db.SaveChanges();
            SetCookie("success-msg", "Job Reported!");
            return RedirectToAction("Job");
        }

        public IActionResult job_detail(int id)
        {
            var deleted_job = _db.job_Posts.Where(x => x.Id == id).FirstOrDefault();
            if (deleted_job.status == "delete")
            {
                return RedirectToAction("job");
            }
            if (id <= 0)
            {
                return RedirectToAction("job");
            }

            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;

            var job = _db.job_Posts.FirstOrDefault(x => x.Id == id);
            if (job == null)
            {
                return RedirectToAction("job");
            }

            var job_applicant = _db.job_Applicants.FirstOrDefault(x => x.Candidate_Id == userid && x.JobPosting_Id == id);
            TempData["disable"] = (job_applicant != null);

            var profile = _db.job_Profiles.FirstOrDefault(x => x.id == job.Company_Id);
            var skills = _db.job_Keywords.Where(x => x.job_id == job.Id).ToList();
            var responsibilities = _db.job_Responsibilities.Where(x => x.job_id == job.Id).ToList();

            TempData["profile"] = profile;
            TempData["skills"] = skills;
            TempData["responsibilities"] = responsibilities;

            return View(job);
        }

        public IActionResult profile_setting()
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            var userdata= _db.registers.Where(x=>x.Id==userid).FirstOrDefault();
            return View(userdata);
        }

        [HttpPost]
        public IActionResult profile_setting(IFormFile image, IFormFile resume)
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            var userdata = _db.registers.FirstOrDefault(x => x.Id == userid);

            if (image == null && resume == null)
            {
                SetCookie("error-msg", "Please upload an image or a resume to update.");
                return RedirectToAction("profile_setting");
            }

            if (resume != null)
            {
                if (Path.GetExtension(resume.FileName).ToLower() != ".pdf")
                {
                    SetCookie("error-msg", "Only PDF format is allowed for resume.");
                    return RedirectToAction("profile_setting");
                }

                string resumeFolder = Path.Combine(_env.WebRootPath, "auth", "uploads", "resume");
                if (!Directory.Exists(resumeFolder))
                {
                    Directory.CreateDirectory(resumeFolder);
                }

                string resumeFileName = Guid.NewGuid().ToString() + Path.GetExtension(resume.FileName);
                var resumeSavePath = Path.Combine(resumeFolder, resumeFileName);

                using (var stream = new FileStream(resumeSavePath, FileMode.Create))
                {
                    resume.CopyTo(stream);
                }

                userdata.resume = resumeFileName;
            }

            if (image != null)
            {
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(image.FileName).ToLower();

                if (!allowedExtensions.Contains(ext))
                {
                    SetCookie("error-msg", "Invalid image format. Only JPG, PNG, WEBP allowed.");
                    return RedirectToAction("profile_setting");
                }

                string imageFolder = Path.Combine(_env.WebRootPath, "auth", "uploads");
                if (!Directory.Exists(imageFolder))
                {
                    Directory.CreateDirectory(imageFolder);
                }

                if (!string.IsNullOrEmpty(userdata.profile_image) && userdata.profile_image.ToLower() != "unknown.png")
                {
                    var oldImagePath = Path.Combine(imageFolder, userdata.profile_image);
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                string imageFileName = Guid.NewGuid().ToString() + ext;
                var imageSavePath = Path.Combine(imageFolder, imageFileName);

                using (var stream = new FileStream(imageSavePath, FileMode.Create))
                {
                    image.CopyTo(stream);
                }

                userdata.profile_image = imageFileName;
                HttpContext.Session.Remove("user");
                var userData = JsonConvert.SerializeObject(new
                {
                    Id = data.Id,
                    Username = data.Username,
                    Email = data.Email,
                    RoleId = data.RoleId,
                    RoleName = data.RoleName,
                    ProfileImage = userdata.profile_image,
                });
                HttpContext.Session.SetString("user", userData);
            }

            _db.SaveChanges();
            SetCookie("success-msg", "Profile updated successfully!");
            return RedirectToAction("profile_setting");
        }


        public IActionResult job_applying(string linkedin, string portfolio, int id)
        {
            var link = "https://localhost:7273/Client/job_detail/"+id;
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;

            var userdata = _db.registers.FirstOrDefault(x => x.Id == userid);
            var job_applicant = _db.job_Applicants.FirstOrDefault(x => x.Candidate_Id == userid && x.JobPosting_Id == id);

            var job_profile = _db.job_Posts.Include(y=>y.Profile).Where(x => x.Id == id).FirstOrDefault();

            if(job_profile.ApplyingLastDate < DateTime.Now)
            {
                SetCookie("info-msg", "You're late for this job");
                return RedirectToAction("job_detail", new { id = id });
            }

            if (job_applicant != null)
            {
                SetCookie("error-msg", "You have already applied on this job");
                return RedirectToAction("job_detail", new { id = id });
            }

            if (userdata.resume == null)
            {
                SetCookie("info-msg", "Please update your resume first.");
                return RedirectToAction("profile_setting");
            }

            Job_Applicant job_Applicant = new Job_Applicant()
            {
                Linkedin_Link = linkedin,
                Portfolio_Link = portfolio,
                ResumePath = userdata.resume,
                JobPosting_Id = id,
                Candidate_Id = userdata.Id,
                Shortlist = "pending"
            };

            Applied_Job_mail ajm = new Applied_Job_mail(job_profile.Email,userdata.username , job_profile.Title , link, userdata.email);
            ThankYou_Applicant_Mail tam = new ThankYou_Applicant_Mail(userdata.email,userdata.username,job_profile.Title,job_profile.Profile.CompanyName);

            _db.job_Applicants.Add(job_Applicant);
            _db.SaveChanges();

            SetCookie("success-msg", "Successfully applied");

            return RedirectToAction("job_detail", new { id = id });
        }


        [HttpGet]
        public ActionResult ChatBox(int receiverId = 0)
        {
            var client = HttpContext.Session.GetString("user");
            if (client == null)
                return RedirectToAction("Login", "Auth");

            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int userid = (int)data.Id;

            // Step 1: Find all companies this candidate has chatted with
            var conversations = _db.chatMessages
                .Where(x => x.SenderId == userid || x.ReceiverId == userid)
                .AsEnumerable()
                .GroupBy(x => new
                {
                    User1 = Math.Min(x.SenderId, x.ReceiverId),
                    User2 = Math.Max(x.SenderId, x.ReceiverId)
                })
                .Select(g => g.OrderByDescending(m => m.SentAt).FirstOrDefault())
                .ToList();

            var otherUserIds = conversations
                .Select(m => m.SenderId == userid ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToList();

            // Step 2: Get job owner profiles
            var profileList = _db.job_Profiles
                .Where(x => otherUserIds.Contains(x.id))
                .ToList();

            var freelancerlist = _db.registers
                .Where(x => otherUserIds.Contains(x.Id)&&x.role_id==2)
                .ToList();

            // Prevent self-chat
            if (userid == receiverId)
            {
                SetCookie("error-msg", "Don't send a message to yourself.");
                return RedirectToAction("ChatBox");
            }

            // Step 3: Fetch all messages (in both directions)
            List<ChatMessage> messages = new List<ChatMessage>();

            if (receiverId != 0)
            {
                messages = _db.chatMessages
                    .Where(m =>
                        (m.SenderId == userid && m.ReceiverId == receiverId) ||
                        (m.SenderId == receiverId && m.ReceiverId == userid))
                    .OrderBy(m => m.SentAt)
                    .ToList();

                var unseen = messages
                    .Where(m => m.ReceiverId == userid && m.seen == "unseen")
                    .ToList();

                foreach (var msg in unseen)
                    msg.seen = "seen";

                _db.SaveChanges();
            }

            ViewBag.SenderId = userid;
            ViewBag.ReceiverId = receiverId;
            ViewBag.ActiveCompanyId = receiverId;
            TempData["company_list"] = profileList;
            TempData["freelance_list"] = freelancerlist;
            return View(messages);
        }

        [HttpGet]
        public IActionResult ChatBoxPartial(int receiverId)
        {
            var client = HttpContext.Session.GetString("user");
            if (client == null) return Unauthorized();

            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int senderId = (int)data.Id;

            var messages = _db.chatMessages
                .Where(m => (m.SenderId == senderId && m.ReceiverId == receiverId)
                         || (m.SenderId == receiverId && m.ReceiverId == senderId))
                .OrderBy(m => m.SentAt)
                .ToList();

            var unseen = messages.Where(m => m.ReceiverId == senderId && m.seen == "unseen").ToList();
            foreach (var m in unseen) m.seen = "seen";
            _db.SaveChanges();

            ViewBag.SenderId = senderId;
            return PartialView("_ClientChatPartial", messages);
        }



        [HttpPost]
        public async Task<ActionResult> Send(int senderId, int receiverId, string message)
        {
            _db.chatMessages.Add(new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                MessageText = message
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

        
        public IActionResult JobHistory()
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            var blockedJobIds = _db.reports
                                   .Where(x => x.user_id == userid)
                                   .Select(x => x.job_id)
                                   .Distinct()
                                   .ToList();
            var job_history_list=_db.job_Applicants.Include(y => y.Job_Posting).ThenInclude(z=>z.Profile).Where(x => x.Candidate_Id == userid && x.Job_Posting.status!="delete" && !blockedJobIds.Contains(x.JobPosting_Id)).ToList();
            TempData["job_list"] = job_history_list;
            var shortlist = _db.job_Applicants.Include(y => y.Job_Posting).ThenInclude(z => z.Profile).Where(x => x.Candidate_Id == userid && x.Shortlist == "shortlist" && x.Shortlist != "pending" && x.Shortlist != "rejected" && x.Job_Posting.status != "delete" && !blockedJobIds.Contains(x.JobPosting_Id)).ToList();
            TempData["shortlist"] = shortlist;
            return View(job_history_list);
        }

        public IActionResult GigIndex(int minimum, int maximum,string owner,string category)
        {

            var gigquery = _db.gigs.Include(y => y.GigImages).Include(z => z.Packages).Include(u => u.User).Where(x=>x.IsActive==true && x.blocked != "blocked");
            var gig = gigquery.AsEnumerable();


            if (!string.IsNullOrWhiteSpace(owner))
            {
                gig = gig.Where(g => g.User.username != null &&
                                       g.User.username.ToLower().Contains(owner.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(category))
            {
                gig = gig.Where(g => g.Category == category);
            }
            if (minimum > 0 && maximum > 0)
            {
                gig = gig.Where(g => g.Packages?.FirstOrDefault() is { Price: var p }
                     && p >= minimum
                     && p <= maximum);

            }
            var data = gig.OrderByDescending(g =>g.CreatedAt).ToList();

            return View(data);
        }

        public IActionResult Gig_detail(int id)
        {
           
            var data = _db.gigs.Include(o => o.Orders).ThenInclude(u=>u.User).Include(p => p.Packages).Include(f => f.faqs).Include(i => i.GigImages).Include(u => u.User).Where(x => x.GigId == id).FirstOrDefault();
            if (data == null)
            {
                SetCookie("error-msg", "Please Select Gig First");
                return RedirectToAction("GigIndex");
            }
            ViewBag.PublishableKey = _publishableKey;
            return View(data);
        }

        [HttpPost]
        public IActionResult custompay(int payment, int id)
        {
            try
            {
                var client = HttpContext.Session.GetString("user");
                var data = JsonConvert.DeserializeObject<dynamic>(client);
                var userid = (int)data.Id;
                var gigid = _db.gigPackages.Where(x => x.PackageId == id).FirstOrDefault();
                // Check if a pending order already exists
                var record = _db.orders.FirstOrDefault(x => x.BuyerId == userid && x.GigId == gigid.GigId &&
                                                           (x.Status.ToLower() == "pending"));

                var paymnt = _db.payment.Where(x => x.user_id == userid).FirstOrDefault();
                if (paymnt == null)
                {
                    SetCookie("info-msg", " Integrate your Payment account");
                    return Json(new { error = "Integrate your Payment account" });
                }


                if (record != null)
                {
                    SetCookie("error-msg", "Order already in pending");
                    return Json(new { error = "Order already in pending" });
                }
                
                

                // Default Stripe account
                var destinationAccountId = _defaultkey;

                // Create Stripe Checkout Session
                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = payment * 100, // cents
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
                    SuccessUrl = Url.Action("Success", "Client", new { id = id}, Request.Scheme),
                    CancelUrl = Url.Action("Cancel", "Client", new { id = id }, Request.Scheme),

                    PaymentIntentData = new SessionPaymentIntentDataOptions
                    {
                        TransferData = new SessionPaymentIntentDataTransferDataOptions
                        {
                            Destination = destinationAccountId
                        }
                    }
                };

                var service = new SessionService();
                var session = service.Create(options);

                return Json(new { id = session.Id });
            }
            catch (StripeException ex)
            {
                return Json(new { error = $"Stripe Error: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return Json(new { error = $"Error: {ex.Message}" });
            }
        }

        public IActionResult Success(int id)
        {
            return RedirectToAction("order_booked", new {id = id});
        }

        public IActionResult Cancel(int id)
        {
            var gigid = _db.gigPackages.Where(x => x.PackageId == id).FirstOrDefault();
            SetCookie("error-msg", "Payment Cancelled");
            return RedirectToAction("Gig_detail", new {id = gigid.GigId});
        }
        public IActionResult order_booked(int id)
        {
            var gigid = _db.gigPackages.Where(x => x.PackageId == id).FirstOrDefault();
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            Order order = new Order()
            {
                Amount = gigid.Price,
                BuyerId = userid,
                GigId = gigid.GigId,
                OrderDate = DateTime.Now,
                Status = "pending",
                review="pending"
            };
            _db.orders.Add(order);
            _db.SaveChanges();
            SetCookie("success-msg", "Order placed");
            return RedirectToAction("Gig_detail", new { id = gigid.GigId });
        }

        [HttpGet]
        public IActionResult GetUnseenCount()
        {
            return ViewComponent("UnseenChatCount");
        }

        public IActionResult f_msg(int f_id ,string msg,int g_id)
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;

            ChatMessage chatMessage = new ChatMessage()
            {
                MessageText = msg,
                SenderId = userid,
                ReceiverId = g_id,
                
            };
            _db.chatMessages.Add(chatMessage);
            _db.SaveChanges();
            SetCookie("success-msg", "msg placed");
            return RedirectToAction("Gig_detail", new { id = g_id });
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
                    var client = HttpContext.Session.GetString("user");
                    var data = JsonConvert.DeserializeObject<dynamic>(client);
                    var userid = (int)data.Id;
                    var _data = _db.payment.Where(x => x.Account_Id == request.DeveloperAccountId || x.user_id == userid).FirstOrDefault();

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

        public IActionResult Order_video()
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            var order_status = _db.orders.Include(u => u.User).Include(y=>y.Gig).Include(y=>y.orderitems).Where(s=>s.BuyerId==userid && s.Status == "client_checking").ToList();
            return View(order_status);
        }
        public IActionResult Order_status()
        {
            var client = HttpContext.Session.GetString("user");
            var data = JsonConvert.DeserializeObject<dynamic>(client);
            var userid = (int)data.Id;
            var order_status = _db.orders.Include(u => u.User).Include(y => y.Gig).Include(y => y.orderitems).Where(s => s.BuyerId == userid).ToList();
            return View(order_status);
        }

        public IActionResult O_Action(int id, string data)
        {
            // Find the order by id
            var order = _db.orders.FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                SetCookie("error-msg","Order not found!");
                return RedirectToAction("Index"); // Or appropriate page
            }

            // Update order status based on data
            if (data == "satisfied")
            {
                order.Status = "satisfied";
            }
            else if (data == "rejected")
            {
                order.Status = "rejected";
                order.review = "Order Cancelled";
            }
            else
            {
                SetCookie("error-msg","Invalid action!");
                return RedirectToAction("Order_video");
            }

            _db.SaveChanges();

            SetCookie("success-msg", $"Order {order.OrderId} marked as {order.Status}.");
            return RedirectToAction("Order_video"); // Redirect back to order list
        }

        public IActionResult SubmitReview(int orderId ,string reviewText)
        {
            var data = _db.orders.Where(x => x.OrderId == orderId).Include(g=>g.Gig).FirstOrDefault();
            if (data != null)
            {
                if(reviewText != null)
                {
                    data.review = reviewText;
                    _db.SaveChanges();
                    SetCookie("success-msg", "review updated!");
                }
                else
                {
                    SetCookie("error-msg", "null review inserted!");
                }
            }
            else
            {
                SetCookie("error-msg", "data not found!");
            }
            return RedirectToAction("Gig_detail" , new {id = data.Gig.GigId});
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
