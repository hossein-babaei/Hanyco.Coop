using Hanyco.Coop.Data;
using Hanyco.Coop.Models;
using Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using reCAPTCHA.AspNetCore;
using System;
using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Hanyco.Coop.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly IRecaptchaService _recaptcha;
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public HomeController(
            IEmailSender emailSender,
            IRecaptchaService recaptcha,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _emailSender = emailSender;
            _recaptcha = recaptcha;
            db = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                TempData["msg"] = "شما در حال حاضر انلاین هستید. |danger";
                return RedirectToAction("Index", "Home");
            }
            ViewBag.returnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM Input, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true

                Input.Password = Input.Password.PersianToEnglish();
                Input.Email = Input.Email.PersianToEnglish();

                var user = await _userManager.Users.SingleOrDefaultAsync(a => a.Email.Equals(Input.Email));

                if (user != null)
                {
                    if (user.IsBlocked)
                    {
                        TempData["msg"] = $"حساب شما مسدود است. {user.BlockReason} |danger";
                        return RedirectToAction("Index");
                    }

                    var result = await _signInManager.PasswordSignInAsync(userName: Input.Email, password: Input.Password, isPersistent: Input.RememberMe, lockoutOnFailure: true);
                    if (result.Succeeded)
                    {
                        if (string.IsNullOrEmpty(returnUrl))
                        {
                            var applicantInfo = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(user.Id));
                            if (applicantInfo != null && applicantInfo.IsCompleted)
                                return RedirectToAction("Review", "Form");
                            else
                                return RedirectToAction("Index", "Form");
                        }
                        else
                            return LocalRedirect(returnUrl);
                    }
                    else if (result.RequiresTwoFactor)
                    {
                        return RedirectToAction("LoginWith2fa", new { Input.RememberMe });
                    }
                    else if (result.IsLockedOut)
                    {
                        ModelState.AddModelError(string.Empty, $"به دلیل تلاش های نا موفق شما برای ورود به سیستم تا {user.LockoutEnd.Value.Minute} دقیقه دیگر حساب شما مسدود است");
                    }
                    else
                    {
                        if (!await _userManager.IsEmailConfirmedAsync(user))
                        {
                            TempData["msg"] = "حساب کاربری شما فعال نشده است. |danger";
                            return RedirectToAction(nameof(ResendEmail), new { Email = Input.Email });
                        }
                        ModelState.AddModelError(string.Empty, "خطای ورود به سیستم! ایمیل یا کلمه عبور را اشتباه وارد کرده باشید.");
                    }
                }
            }
            return View();
        }

        [HttpGet]
        public IActionResult Register(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.returnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM Input, string returnUrl = null)
        {
            var recaptcha = await _recaptcha.Validate(Request);
            if (recaptcha.success)
            {
                if (ModelState.IsValid)
                {
                    Input.Email = Input.Email.PersianToEnglish();

                    var user = new ApplicationUser
                    {
                        UserName = Input.Email,
                        Firstname = Input.Firstname,
                        Lastname = Input.Lastname,
                        RegisterDate = DateTime.Now,
                        Email = Input.Email,
                        IsBlocked = false
                    };

                    Input.Password = Input.Password.PersianToEnglish();
                    Input.ConfirmPassword = Input.ConfirmPassword.PersianToEnglish();
                    var result = await _userManager.CreateAsync(user, Input.Password);
                    if (result.Succeeded)
                    {
                        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                        var callbackUrl = Url.Action(
                            "ConfirmEmail", "Home",
                            values: new { userId = user.Id, code = code, returnUrl = returnUrl },
                            protocol: Request.Scheme);

                        await _emailSender.SendEmailAsync(Input.Email, "تایید حساب",
                            $"<div dir='rtl'>لطفا جهت تایید حساب کاربری خود <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>اینجا را کلیک کنید</a>.</div>");

                        if (_userManager.Options.SignIn.RequireConfirmedAccount)
                        {
                            return RedirectToAction("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                        }
                        else
                        {
                            await _signInManager.SignInAsync(user, isPersistent: false);
                            return LocalRedirect(returnUrl);
                        }
                    }
                    foreach (var error in result.Errors)
                    {
                        if (error.Code.Equals("PasswordRequiresLower"))
                        {
                            error.Description = "کلمه عبور باید حاوی یک حرف انگلیسی کوچک باشد ('a'-'z')";
                        }
                        if (error.Code.Equals("PasswordRequiresDigit"))
                        {
                            error.Description = "کلمه عبور باید حاوی یک عدد باشد ('0'-'9')";
                        }
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> RegisterConfirmation(string email)
        {
            if (email == null)
            {
                return RedirectToAction("Index");
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound($"Unable to load user with email '{email}'.");
            }

            return View();
        }

        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{userId}'.");
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                TempData["msg"] = "حساب شما با موفقیت فعال شد. جهت ادامه وارد شوید. |success";
                return RedirectToAction(nameof(Login));
            }
            else
            {
                TempData["msg"] = "هنگام فعالسازی حساب کاربری شما خطایی رخ داده است. |danger";
                return RedirectToAction(nameof(ResendEmail));
            }
        }

        [HttpGet]
        public IActionResult ResendEmail(SendNewCodeVM m)
        {
            return View(m);
        }

        [HttpPost]
        public async Task<IActionResult> ResendEmailConfirmation(SendNewCodeVM m)
        {
            if (!ModelState.IsValid)
            {
                return View(m);
            }

            var user = await _userManager.FindByEmailAsync(m.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Verification email sent. Please check your email.");
                return View();
            }

            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Home/ConfirmEmail",
                pageHandler: null,
                values: new { userId = user.Id, code = code },
                protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(m.Email, "تایید حساب",
                $"<div dir='rtl'>لطفا جهت تایید حساب کاربری خود <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>اینجا را کلیک کنید</a>.</div>");

            TempData["msg"] = "لینک فعالسازی برای شما ارسال شد. لطفا ایمیل خود را بررسی کنید. |success";
            return View();
        }

        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            TempData["msg"] = "با موفقیت از سیستم خارج شدید. |success";
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(SendNewCodeVM Input)
        {
            if (ModelState.IsValid)
            {
                Input.Email = Input.Email.PersianToEnglish();
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return RedirectToAction("ResetPassword");
                }
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);

                // For more information on how to enable account confirmation and password reset please 
                // visit https://go.microsoft.com/fwlink/?LinkID=532713

                var callbackUrl = Url.Action(
                    "ResetPassword", "Home",
                    values: new { code },
                    protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(
                    Input.Email,
                    "بازیابی کلمه عبور",
                    $"<div dir='rtl'>جهت بازیابی کلمه عبور و تنظیم نمودن کلمه عبور جدید <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>اینجا کلیک کنید</a>.</div>");
            }
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string code = null)
        {
            if (code == null)
            {
                return BadRequest("A code must be supplied for password reset.");
            }
            else
            {
                var model = new ResetPasswordVM
                {
                    Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
                };
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM Input)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            Input.Email = Input.Email.PersianToEnglish();
            Input.Code = Input.Code.PersianToEnglish();
            Input.Password = Input.Password.PersianToEnglish();

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToPage("ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                return RedirectToPage("ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View();
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
