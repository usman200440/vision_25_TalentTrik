using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using Vision_2025__GigHire_.Models;
using Vision_2025__GigHire_.Models.auth;
using Vision_2025__GigHire_.Models.Authentication_Filters;
using Vision_2025__GigHire_.Models.Mails;

namespace Vision_2025__GigHire_.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [Guest]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public GigHireContext _db;
        IHostEnvironment env;
        public HomeController(ILogger<HomeController> logger , GigHireContext db , IHostEnvironment en)
        {
            _db = db;
            _logger = logger;
            env= en;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Chatbot()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password, int role)
        {
            var user = _db.registers.FirstOrDefault(x =>
                (x.username == username || x.email == username) && x.role_id == role);

            var roleName = _db.roles.FirstOrDefault(r => r.Id == role)?.RoleName ?? "selected role";

            if (user == null)
            {
                SetCookie("error-msg", $"No record found in {roleName}");
                return RedirectToAction("Login");
            }
            if (user.status != "active")
            {
                SetCookie("error-msg", "User Blocked by admin");
                return RedirectToAction("Login");
            }
            if (user.password != password)
            {
                SetCookie("error-msg", "Incorrect Password");
                return RedirectToAction("Login");
            }

            var userData = JsonConvert.SerializeObject(new
            {
                Id = user.Id,
                Username = user.username,
                Email = user.email,
                RoleId = user.role_id,
                RoleName = user.roles?.RoleName,
                ProfileImage = user.profile_image
            });

            switch (user.role_id)
            {
                case 2:
                    HttpContext.Session.SetString("user", userData);
                    return RedirectToAction("Index", "Freelance");

                case 3:
                    HttpContext.Session.SetString("user", userData);
                    return RedirectToAction("Index", "JobAdmin");

                case 4:
                    HttpContext.Session.SetString("user", userData);
                    return RedirectToAction("Index", "Client");

                default:
                    SetCookie("error-msg", "Role not recognized.");
                    return RedirectToAction("Login");
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Register r , IFormFile profileImageFile)
        {
            if (r == null) 
            {
                SetCookie("error-msg", "Null Record Inserted");
            }
            else 
            {
                if(r.email == "admin@gmail.com" || r.username == "admin")
                {
                    SetCookie("error-msg", "User already registered");
                    return RedirectToAction("Register");
                }
                var data = _db.registers.Where(x => x.email == r.email && x.role_id == r.role_id).FirstOrDefault();
                if(data != null)
                {
                    SetCookie("error-msg", "User already registered");
                }
                else
                {
                    var username=_db.registers.Where(x=>x.username==r.username).FirstOrDefault();
                    if(username != null)
                    {
                        SetCookie("error-msg", "username already in used");
                    }
                    else
                    {
                        Random rnd = new Random();
                        int code = rnd.Next(100000, 999999);
                        string otpCode = code.ToString();

                        var register_data = JsonConvert.SerializeObject(r);
                        HttpContext.Session.SetString("user_data", register_data);

                        SetCookiewithTime("code", otpCode,120);
                        VerifyCode codemail = new VerifyCode(r.email , otpCode , "Registration","CodeVerification");


                        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                        if (profileImageFile != null && !string.IsNullOrEmpty(profileImageFile.FileName))
                        {
                            var filename = $"{timestamp}_{Guid.NewGuid()}{Path.GetExtension(profileImageFile.FileName)}";
                            SetCookiewithTime("UploadedFileName", filename, 120);

                            HttpContext.Session.SetString("FileExtension", Path.GetExtension(profileImageFile.FileName));

                            using (var ms = new MemoryStream())
                            {
                                profileImageFile.CopyTo(ms);
                                HttpContext.Session.Set("RawProfileImage", ms.ToArray());
                            }
                        }

                        return RedirectToAction("CodeVerification");

                    }
                }
            }
            return RedirectToAction("Register");
        }

        public IActionResult CodeVerification()
        {
            var expectedOtp = Request.Cookies["code"];
            if (string.IsNullOrEmpty(expectedOtp))
            {
                SetCookie("error-msg","OTP has expired or empty. Please request a new one.");
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult CodeVerification(string verification_code)
        {
            var userData = HttpContext.Session.GetString("user_data");
            Register register = userData != null ? JsonConvert.DeserializeObject<Register>(userData) : null;
            var expectedOtp = Request.Cookies["code"];
            var fileName = Request.Cookies["UploadedFileName"];
            var fileExtension = HttpContext.Session.GetString("FileExtension");
            var imageBytes = HttpContext.Session.Get("RawProfileImage");

            if (verification_code == expectedOtp)
            {
                if (!string.IsNullOrEmpty(fileName) && imageBytes != null)
                {
                    var folder = Path.Combine(env.ContentRootPath, "wwwroot/auth/uploads");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    var finalPath = Path.Combine(folder, fileName);

                    using (var fs = new FileStream(finalPath, FileMode.Create))
                    {
                        fs.Write(imageBytes, 0, imageBytes.Length);
                    }

                    _db.registers.Add(register);
                    register.profile_image= fileName;
                    _db.SaveChanges();
                    SetCookie("success-msg", "User Registered Successfully.");
                }
                else
                {
                    _db.registers.Add(register);
                    register.profile_image = "unknown.png";
                    _db.SaveChanges();
                    SetCookie("success-msg", "User Registered Successfully.");
                }
                return RedirectToAction("Login");
            }
            else
            {
                SetCookie("error-msg", "Invalid verification code.");
                return RedirectToAction("CodeVerification");
            }
            
        }

        public IActionResult LoginAdmin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginAdmin(string email, string password)
        {
            var user = _db.registers.FirstOrDefault(x => x.username == email || x.email == email);
            if (user != null)
            {
                if (user.role_id == 1)
                {
                    if (user.password == password)
                    {
                        var userData = JsonConvert.SerializeObject(new
                        {
                            Id = user.Id,
                            Username = user.username,
                            Email = user.email,
                            RoleId = user.role_id,
                            RoleName = user.roles?.RoleName,
                            ProfileImage = user.profile_image
                        });
                        HttpContext.Session.SetString("user", userData);
                        return RedirectToAction("Index", "Admin");
                    }
                    else
                    {
                        SetCookie("error-msg", "Incorrect Password");
                        return RedirectToAction("LoginAdmin");
                    }
                }
                else
                {
                    SetCookie("error-msg", "Role not recognized.");
                    return RedirectToAction("LoginAdmin");
                }
            }
            else
            {
                SetCookie("error-msg", "Admin Not Found");
                return RedirectToAction("LoginAdmin");
            }
            return View();
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string username , int role_id)
        {
            var data = _db.registers.Where(x=>(x.email ==  username || x.username == username) && x.role_id==role_id).FirstOrDefault();
            if (data != null)
            {
                Random rnd = new Random();
                int code = rnd.Next(100000, 999999);
                string otpCode = code.ToString();
                SetCookiewithTime("forgetcode", otpCode, 120);
                VerifyCode mail = new VerifyCode(data.email, otpCode,"Forget Password process" , "CodeVerificationPassword");
                var userdata = JsonConvert.SerializeObject(data);
                HttpContext.Session.SetString("forgetdata", userdata);
                return RedirectToAction("CodeVerificationPassword");
            }
            else
            {
                SetCookie("error-msg", "Record not Found");
                return RedirectToAction("ForgotPassword");
            }
        }

        public IActionResult CodeVerificationPassword()
        {
            var expectedOtp = Request.Cookies["forgetcode"];
            if (string.IsNullOrEmpty(expectedOtp))
            {
                SetCookie("error-msg", "OTP has expired or empty. Please request a new one.");
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult CodeVerificationPassword(string verification_code)
        {
            var expectedOtp = Request.Cookies["forgetcode"];
            if (expectedOtp == verification_code)
            {
                SetCookiewithTime("changepassword", "confirmation", 3600);
                return RedirectToAction("NewPassword");
            }
            else
            {
                SetCookie("error-msg", "Invalid Code");
                return RedirectToAction("CodeVerificationPassword");
            }
            
        }

        public IActionResult NewPassword()
        {
            var page_validate = Request.Cookies["changepassword"];
            if (!string.IsNullOrEmpty(page_validate))
            {
                return View();
            }
            else
            {
                return RedirectToAction("ForgotPassword");
            }
        }

        [HttpPost]
        public IActionResult NewPassword(string password)
        {
            if (password != null)
            {
                var userData = HttpContext.Session.GetString("forgetdata");
                Register register = userData != null ? JsonConvert.DeserializeObject<Register>(userData) : null;

                var data = _db.registers.Where(x => x.Id == register.Id).FirstOrDefault();
                data.password = password;
                _db.SaveChanges();
                SetCookie("success-msg", "password change successfully");

                return RedirectToAction("ForgotPassword");
            }
            else
            {
                SetCookie("error-msg", "empty password inserted");
                return RedirectToAction("ForgotPassword");
            }
        }


        public IActionResult Role_Seeder()
        {
            var rolesToInsert = new List<Roles>
    {
        new Roles { RoleName = "super_admin" },
        new Roles { RoleName = "freelance_admin" },
        new Roles { RoleName = "job_admin" },
        new Roles { RoleName = "client" }
    };

            int insertedCount = 0;
            int existedCount = 0;

            foreach (var role in rolesToInsert)
            {
                bool exists = _db.roles.Any(r => r.Id == role.Id || r.RoleName.ToLower() == role.RoleName.ToLower());
                if (!exists)
                {
                    _db.roles.Add(role);
                    insertedCount++;
                }
                else
                {
                    existedCount++;
                }
            }

            if (insertedCount > 0)
            {
                _db.SaveChanges();
                SetCookie("success-msg", $"{insertedCount} new role(s) inserted. {existedCount} already existed.");

            }
            else
            {
                SetCookie("info-msg", "All roles already exist.");
            }

            return RedirectToAction("Login");
        }
        public IActionResult Admin_Seeder()
        {
            var data = _db.roles.FirstOrDefault(x => x.RoleName != null && x.RoleName.ToLower() == "super_admin");

            if (data == null || data.Id == null)
            {
                SetCookie("error-msg", "Admin role not found or invalid RoleId. Please run Role_Seeder");
                return RedirectToAction("Login");
            }

            var admin = _db.registers.FirstOrDefault(x => x.username == "admin");
            if (admin != null)
            {
                SetCookie("error-msg", "Admin already inserted");
                return RedirectToAction("Login");
            }

            Register user = new Register()
            {
               username= "admin",
               password= "admin123",
               email="admin@gmail.com",
               role_id= data.Id,
               profile_image = "unknown.png",
            };

            _db.registers.Add(user);
            _db.SaveChanges();
            SetCookie("success-msg", "Admin Data registered");

            return RedirectToAction("Login");
        }

      

        private void SetCookie(string cookieName, string cookieValue)
        {
            CookieOptions option = new CookieOptions
            {
                Expires = DateTime.Now.AddSeconds(3) // Expires in 3 seconds
            };
            HttpContext.Response.Cookies.Append(cookieName, cookieValue, option);
        }

        private void SetCookiewithTime(string cookieName, string cookieValue ,int time)
        {
            CookieOptions option = new CookieOptions
            {
                Expires = DateTime.Now.AddSeconds(time) // Expires in 3 seconds
            };
            HttpContext.Response.Cookies.Append(cookieName, cookieValue, option);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
