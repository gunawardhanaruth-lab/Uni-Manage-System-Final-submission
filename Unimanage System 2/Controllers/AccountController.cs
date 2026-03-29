using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Security.Cryptography;
using System.Text;
using Unimanage_System_2.Models;

namespace Unimanage_System_2.Controllers
{
    public class AccountController : Controller
    {
        private UniManageDataModel db = new UniManageDataModel(); // CHANGE THIS TO YOUR CONTEXT NAME

        // Password Hashing Helper
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please fill in all required fields.";
                return View(model);
            }

            try
            {
                string hashedPassword = HashPassword(model.Password);
                Unimanage_System_2.Models.User user = null;

                // Explicitly perform a "Dirty Read" to bypass any hanging locks in SQL Server Management Studio
                using (var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                {
                    user = db.Users.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hashedPassword);
                    transaction.Commit(); // Close transaction
                }

                if (user != null)
                {
                    string userRole = user.Role != null ? user.Role.RoleName : "Student";
                    Session["UserName"] = user.FullName;
                    Session["UserRole"] = userRole;

                    // Serialize the Role into the secure Auth Cookie so Global.asax doesn't have to query the DB
                    var ticket = new FormsAuthenticationTicket(
                        1, 
                        user.Email, 
                        DateTime.Now, 
                        DateTime.Now.AddDays(7), // Persistent login
                        model.RememberMe, 
                        userRole // UserData property elegantly stores the Role 
                    );
                    
                    string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                    var authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
                    {
                        HttpOnly = true,
                        Expires = ticket.Expiration
                    };
                    Response.Cookies.Add(authCookie);

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    if (userRole == "Administrator") return RedirectToAction("Dashboard", "Admin");
                    if (userRole == "Lecturer") return RedirectToAction("Dashboard", "Lecturer");
                    return RedirectToAction("Dashboard", "Student");
                }

                ViewBag.Error = "Invalid email or password. Please try again or register a new account.";
                ModelState.AddModelError("", "Invalid email or password.");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "System Error: " + ex.Message + (ex.InnerException != null ? " - " + ex.InnerException.Message : "");
                ModelState.AddModelError("", ViewBag.Error);
            }

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public ActionResult Register()
        {
            // Only allow Admins to register Lecturers and Students
            ViewBag.RoleID = new SelectList(db.Roles.Where(r => r.RoleName != "Administrator"), "RoleID", "RoleName");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var userExists = db.Users.Any(u => u.Email == model.Email);
                    if (userExists)
                    {
                        ModelState.AddModelError("Email", "Email already exists.");
                    }
                    else
                    {
                        string hashedPassword = HashPassword(model.Password);
                        var user = new User
                        {
                            FullName = model.FullName,
                            Email = model.Email,
                            PasswordHash = hashedPassword,
                            RoleID = model.RoleID,
                            IsActive = true,
                            CreatedAt = DateTime.Now
                        };
                        db.Users.Add(user);
                        db.SaveChanges();
                        
                        // Also create a corresponding student/lecturer/admin record based on role
                        var role = db.Roles.Find(model.RoleID);
                        if (role != null)
                        {
                            if (role.RoleName == "Student")
                            {
                                db.Students.Add(new Student { UserID = user.UserID, RegistrationNo = "STU" + user.UserID, Department = "General", AcademicStatus = "Active", CreatedAt = DateTime.Now, EnrollmentYear = DateTime.Now.Year });
                            }
                            else if (role.RoleName == "Lecturer")
                            {
                                db.Lecturers.Add(new Lecturer { 
                                    UserID = user.UserID, 
                                    EmployeeNo = "LEC" + user.UserID, 
                                    Department = "General", 
                                    Specialization = "General", 
                                    MaxCourseLoad = 4, 
                                    CreatedAt = DateTime.Now 
                                });
                            }
                            else if (role.RoleName == "Administrator")
                            {
                                db.Administrators.Add(new Administrator { UserID = user.UserID, AdminCode = "ADM" + user.UserID, AdminLevel = "Standard", ManagedDept = "IT", CreatedAt = DateTime.Now });
                            }
                            db.SaveChanges();
                        }

                        TempData["SuccessMessage"] = "User " + model.FullName + " created successfully!";
                        return RedirectToAction("Dashboard", "Admin");
                    }
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                {
                    foreach (var validationErrors in dbEx.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            ModelState.AddModelError("", "Validation Error: Property: " + validationError.PropertyName + " Error: " + validationError.ErrorMessage);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Exception realex = ex;
                    while (realex.InnerException != null)
                        realex = realex.InnerException;
                        
                    ModelState.AddModelError("", "Database Error: " + realex.Message);
                }
            }

            ViewBag.RoleID = new SelectList(db.Roles.Where(r => r.RoleName != "Administrator"), "RoleID", "RoleName", model.RoleID);
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult LogOff()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // Standard ASP.NET helper to prevent ManageController errors
        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri) : this(provider, redirectUri, null)
            {
            }

            // This is the specific constructor the error is looking for!
            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new Microsoft.Owin.Security.AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary["XsrfKey"] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
    }
}