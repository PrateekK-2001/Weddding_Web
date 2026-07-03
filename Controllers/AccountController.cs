using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WeddingMarketPlace.Models;
using WeddingMarketPlace.Services;

namespace WeddingMarketPlace.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly EmailService _emailService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            EmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string fullName, string email,
            string phone, string password,
            string confirmPassword, string city)
        {
            if (string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(city))
            {
                TempData["Error"] =
                    "Please fill all required fields.";
                return View();
            }

            if (password != confirmPassword)
            {
                TempData["Error"] =
                    "Passwords do not match.";
                return View();
            }

            if (password.Length < 6)
            {
                TempData["Error"] =
                    "Password must be at least " +
                    "6 characters long.";
                return View();
            }

            if (phone.Length != 10)
            {
                TempData["Error"] =
                    "Phone number must be 10 digits.";
                return View();
            }

            var existingUser = await _userManager
                .FindByEmailAsync(email);

            if (existingUser != null)
            {
                TempData["Error"] =
                    "An account with this email " +
                    "already exists. Please login " +
                    "or use a different email.";
                return View();
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                PhoneNumber = phone,
                City = city,
                Role = "Family",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager
                .CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager
                    .AddToRoleAsync(user, "Family");

                await _signInManager
                    .SignInAsync(user, isPersistent: false);

                var emailCopy = email;
                var nameCopy = fullName;

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService
                            .SendFamilyWelcomeAsync(
                                emailCopy, nameCopy);
                    }
                    catch { }
                });

                TempData["Success"] =
                    "Welcome! Your account has been " +
                    "created successfully.";
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                if (error.Code == "DuplicateUserName")
                {
                    TempData["Error"] =
                        "This email is already registered.";
                }
                else if (error.Code.Contains("Password"))
                {
                    TempData["Error"] =
                        "Password must have at least " +
                        "1 uppercase, 1 lowercase, " +
                        "1 number, and 1 special character.";
                }
                else
                {
                    TempData["Error"] = error.Description;
                }
            }

            return View();
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string email, string password,
            bool rememberMe = false)
        {
            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password))
            {
                TempData["Error"] =
                    "Please enter email and password.";
                return View();
            }

            var result = await _signInManager
                .PasswordSignInAsync(
                    email, password, rememberMe, false);

            if (result.Succeeded)
            {
                var user = await _userManager
                    .FindByEmailAsync(email);

                if (await _userManager
                    .IsInRoleAsync(user!, "Admin"))
                    return RedirectToAction(
                        "Index", "Admin");

                if (await _userManager
                    .IsInRoleAsync(user!, "Vendor"))
                    return RedirectToAction(
                        "Index", "VendorDashboard",
                        new { id = 1 });

                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] =
                "Invalid email or password. " +
                "Please check and try again.";
            return View();
        }

        // GET: /Account/VendorLogin
        public IActionResult VendorLogin()
        {
            return View();
        }

        // POST: /Account/VendorLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VendorLogin(
            string email, string password)
        {
            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password))
            {
                TempData["Error"] =
                    "Please enter email and password.";
                return View();
            }

            var result = await _signInManager
                .PasswordSignInAsync(
                    email, password, false, false);

            if (result.Succeeded)
            {
                var user = await _userManager
                    .FindByEmailAsync(email);

                if (await _userManager
                    .IsInRoleAsync(user!, "Vendor"))
                {
                    return RedirectToAction(
                        "Index", "VendorDashboard",
                        new { id = 1 });
                }

                await _signInManager.SignOutAsync();
                TempData["Error"] =
                    "This account is not a vendor " +
                    "account. Please use the family " +
                    "login page.";
                return View();
            }

            TempData["Error"] =
                "Invalid email or password. " +
                "Please check and try again.";
            return View();
        }

        // =============================================
        // FORGOT PASSWORD
        // =============================================

        // GET: /Account/ForgotPassword
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: /Account/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] =
                    "Please enter your email address.";
                return View();
            }

            // Step 1: Find user
            var user = await _userManager
                .FindByEmailAsync(email);

            if (user == null)
            {
                TempData["Error"] =
                    "No account found with email: " +
                    email + ". Please check and try again.";
                return View();
            }

            // Step 2: Generate token
            string token;
            try
            {
                token = await _userManager
                    .GeneratePasswordResetTokenAsync(user);
            }
            catch (Exception ex)
            {
                TempData["Error"] =
                    "Token generation failed: " + ex.Message;
                return View();
            }

            // Step 3: Build reset link
            var resetLink = Url.Action(
                "ResetPassword", "Account",
                new { email = user.Email, token = token },
                protocol: Request.Scheme);

            if (string.IsNullOrEmpty(resetLink))
            {
                TempData["Error"] =
                    "Failed to generate reset link.";
                return View();
            }

            // Step 4: Send email
            try
            {
                var userName = !string.IsNullOrEmpty(
                    user.FullName) ? user.FullName : "User";

                await _emailService.SendPasswordResetAsync(
                    user.Email!, userName, resetLink);

                TempData["Success"] =
                    "Password reset link has been sent " +
                    "to " + user.Email + "! Please check " +
                    "your inbox and spam folder.";
            }
            catch (Exception ex)
            {
                TempData["Error"] =
                    "STEP 4 FAILED - Email send error: " +
                    ex.Message +
                    " | Inner: " +
                    (ex.InnerException?.Message ?? "none") +
                    " | To: " + user.Email +
                    " | Name: " + (user.FullName ?? "null");
            }

            return View();
        }

        // =============================================
        // RESET PASSWORD
        // =============================================

        // GET: /Account/ResetPassword
        public IActionResult ResetPassword(
            string email, string token)
        {
            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(token))
            {
                TempData["Error"] =
                    "Invalid password reset link.";
                return RedirectToAction(
                    nameof(ForgotPassword));
            }

            ViewBag.Email = email;
            ViewBag.Token = token;
            return View();
        }

        // POST: /Account/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            string email, string token,
            string password, string confirmPassword)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                TempData["Error"] =
                    "Please fill all fields.";
                ViewBag.Email = email;
                ViewBag.Token = token;
                return View();
            }

            if (password != confirmPassword)
            {
                TempData["Error"] =
                    "Passwords do not match.";
                ViewBag.Email = email;
                ViewBag.Token = token;
                return View();
            }

            if (password.Length < 6)
            {
                TempData["Error"] =
                    "Password must be at least " +
                    "6 characters long.";
                ViewBag.Email = email;
                ViewBag.Token = token;
                return View();
            }

            var user = await _userManager
                .FindByEmailAsync(email);

            if (user == null)
            {
                TempData["Error"] =
                    "Invalid reset link. Please " +
                    "request a new one.";
                return RedirectToAction(
                    nameof(ForgotPassword));
            }

            var result = await _userManager
                .ResetPasswordAsync(
                    user, token, password);

            if (result.Succeeded)
            {
                TempData["Success"] =
                    "Your password has been reset " +
                    "successfully! Please login with " +
                    "your new password.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
            {
                TempData["Error"] = error.Description;
            }

            ViewBag.Email = email;
            ViewBag.Token = token;
            return View();
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}