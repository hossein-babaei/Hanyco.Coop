using DNTCaptcha.Core;
using Hanyco.Coop.Data;
using Hanyco.Coop.Models;
using Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using reCAPTCHA.AspNetCore;
using SmsIrRestfulNetCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Hanyco.Coop.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMemoryCache _memoryCache;
        //private readonly IRecaptchaService _recaptcha;
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public HomeController(
            IMemoryCache memoryCache,
            //IRecaptchaService recaptcha,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _memoryCache = memoryCache;
            //_recaptcha = recaptcha;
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

                Input.Password = Input.Password.Trim().PersianToEnglish();
                Input.PhoneNumber = Input.PhoneNumber.Trim().PersianToEnglish();

                var user = await _userManager.FindByNameAsync(Input.PhoneNumber);

                if (user != null)
                {
                    if (user.IsBlocked)
                    {
                        TempData["msg"] = $"حساب شما مسدود است. {user.BlockReason} |danger";
                        return RedirectToAction("Index");
                    }

                    var result = await _signInManager.PasswordSignInAsync(userName: Input.PhoneNumber, password: Input.Password, isPersistent: Input.RememberMe, lockoutOnFailure: true);
                    if (result.Succeeded)
                    {
                        if (await _userManager.IsInRoleAsync(user, "Admin"))
                        {
                            return RedirectToAction(nameof(Index));
                        }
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
                        if (!await _userManager.IsPhoneNumberConfirmedAsync(user))
                        {
                            TempData["msg"] = "حساب کاربری شما فعال نشده است. |danger";
                            return RedirectToAction(nameof(SendNewCode), new { phoneNumber = Input.PhoneNumber });
                        }
                        ModelState.AddModelError(string.Empty, "خطای ورود به سیستم! شماره همراه یا کلمه عبور را اشتباه وارد کرده باشید.");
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
        [ValidateDNTCaptcha(ErrorMessage = "لطفا کد امنیتی را به صورت یک عدد وارد نمائید.",
                    CaptchaGeneratorLanguage = Language.Persian,
                    CaptchaGeneratorDisplayMode = DisplayMode.SumOfTwoNumbers)]
        public async Task<IActionResult> Register(RegisterVM Input, string returnUrl = null)
        {
            //var recaptcha = await _recaptcha.Validate(Request);
            //if (recaptcha.success)
            //{
                if (ModelState.IsValid)
                {
                    Input.PhoneNumber = Input.PhoneNumber.Trim().PersianToEnglish();

                    if (await _userManager.Users.AnyAsync(a => a.PhoneNumber.Equals(Input.PhoneNumber)))
                    {
                        ModelState.AddModelError(string.Empty, "شماره تلفن همراه وارد شده تکراری می باشد.");
                        return View();
                    }

                    var user = new ApplicationUser
                    {
                        UserName = Input.PhoneNumber,
                        RegisterDate = DateTime.Now,
                        PhoneNumber = Input.PhoneNumber,
                        IsBlocked = false
                    };

                    Input.Password = Input.Password.Trim().PersianToEnglish();
                    Input.ConfirmPassword = Input.ConfirmPassword.Trim().PersianToEnglish();
                    var result = await _userManager.CreateAsync(user, Input.Password);
                    if (result.Succeeded)
                    {
                        var code = await _userManager.GenerateChangePhoneNumberTokenAsync(user, Input.PhoneNumber);

                        var token = new Token().GetToken(ConfigurationManager.AppSetting["Sms:Key"], ConfigurationManager.AppSetting["Sms:Secret"]);
                        var ultraFastSend = new UltraFastSend()
                        {
                            Mobile = Convert.ToInt64(Input.PhoneNumber),
                            TemplateId = Convert.ToInt32(ConfigurationManager.AppSetting["Sms:VerificationCodeTemplateId"]),
                            ParameterArray = new List<UltraFastParameters>()
                            {
                                new UltraFastParameters()
                                {
                                    Parameter = "Code", ParameterValue = code
                                }
                            }.ToArray()
                        };
                        var ultraFastSendRespone = new UltraFast().Send(token, ultraFastSend);
                        if (ultraFastSendRespone.IsSuccessful)
                        {
                            _memoryCache.Set("PhoneNumber", user.UserName, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(20) });
                            return RedirectToAction(nameof(ConfirmPhoneNumber));
                        }
                        else
                        {
                            TempData["msg"] = $"{ultraFastSendRespone.Message} |danger";
                            return RedirectToAction(nameof(SendNewCode), new { phoneNumber = user.PhoneNumber });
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
            //}

            // If we got this far, something failed, redisplay form
            return View();
        }

        [HttpGet]
        public IActionResult ConfirmPhoneNumber()
        {
            var mobile = _memoryCache.Get("PhoneNumber");
            if (mobile != null)
            {
                ViewData["PhoneNumber"] = (string)mobile;
                return View();
            }
            else
            {
                return RedirectToAction("SendNewCode");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmPhoneNumber(ConfirmPhoneNumberVM Input)
        {
            if (ModelState.IsValid)
            {
                Input.Code = Input.Code.Trim().PersianToEnglish();
                Input.PhoneNumber = Input.PhoneNumber.Trim().PersianToEnglish();
                var user = await _userManager.FindByNameAsync(Input.PhoneNumber);
                var result = await _userManager.ChangePhoneNumberAsync(user, user.PhoneNumber, Input.Code);
                if (result.Succeeded)
                {
                    user.ConfirmationDate = DateTime.Now;
                    await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        TempData["msg"] = "شماره موبایل شما تایید شد. لطفا وارد شوید. |success";
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        TempData["msg"] = "عملیات با خطا مواجه شد. خطا در برقراری ارتباط با سرور. |danger";
                    }
                }
                else
                {
                    TempData["msg"] = "عملیات با خطا مواجه شد. کد وارد شده صحیح نیست. |danger";
                }
            }
            TempData["msg"] = "درخواست شما غیر مجاز است. |danger";

            var mobile = _memoryCache.Get("PhoneNumber");
            if (mobile != null)
            {
                ViewData["PhoneNumber"] = (string)mobile;
                return View();
            }
            else
            {
                return RedirectToAction("SendNewCode");
            }
        }

        [HttpGet]
        public IActionResult SendNewCode(string phoneNumber)
        {
            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                ViewData["phoneNumber"] = phoneNumber;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendNewCode(SendNewCodeVM Input)
        {
            if (ModelState.IsValid)
            {
                Input.PhoneNumber = Input.PhoneNumber.Trim().PersianToEnglish();
                var user = await _userManager.FindByNameAsync(Input.PhoneNumber);
                if (user != null)
                {
                    var code = await _userManager.GenerateChangePhoneNumberTokenAsync(user, user.PhoneNumber);

                    var token = new Token().GetToken(ConfigurationManager.AppSetting["Sms:Key"], ConfigurationManager.AppSetting["Sms:Secret"]);
                    var ultraFastSend = new UltraFastSend()
                    {
                        Mobile = Convert.ToInt64(Input.PhoneNumber),
                        TemplateId = Convert.ToInt32(ConfigurationManager.AppSetting["Sms:VerificationCodeTemplateId"]),
                        ParameterArray = new List<UltraFastParameters>()
                            {
                                new UltraFastParameters()
                                {
                                    Parameter = "Code", ParameterValue = code
                                }
                            }.ToArray()
                    };
                    var ultraFastSendRespone = new UltraFast().Send(token, ultraFastSend);
                    if (ultraFastSendRespone.IsSuccessful)
                    {
                        _memoryCache.Set("PhoneNumber", user.PhoneNumber, new MemoryCacheEntryOptions { Priority = CacheItemPriority.High, SlidingExpiration = TimeSpan.FromMinutes(20) });
                        ViewData["PhoneNumber"] = Input.PhoneNumber;
                        return RedirectToAction(nameof(ConfirmPhoneNumber));
                    }
                }
            }
            TempData["msg"] = "درخواست شما غیر مجاز است. |danger";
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
                return RedirectToAction(nameof(Index));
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
                Input.PhoneNumber = Input.PhoneNumber.PersianToEnglish();
                var user = await _userManager.FindByNameAsync(Input.PhoneNumber);
                if (user == null || !(await _userManager.IsPhoneNumberConfirmedAsync(user)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    TempData["msg"] = "کاربری با مشخصات ارسالی شما یافت نشد. |danger";
                    return RedirectToAction(nameof(ResetPassword));
                }
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);

                var token = new Token().GetToken(ConfigurationManager.AppSetting["Sms:Key"], ConfigurationManager.AppSetting["Sms:Secret"]);
                var ultraFastSend = new UltraFastSend()
                {
                    Mobile = Convert.ToInt64(Input.PhoneNumber),
                    TemplateId = Convert.ToInt32(ConfigurationManager.AppSetting["Sms:VerificationCodeTemplateId"]),
                    ParameterArray = new List<UltraFastParameters>()
                            {
                                new UltraFastParameters()
                                {
                                    Parameter = "Code", ParameterValue = code
                                }
                            }.ToArray()
                };
                var ultraFastSendRespone = new UltraFast().Send(token, ultraFastSend);
                if (ultraFastSendRespone.IsSuccessful)
                {
                    _memoryCache.Set("ForgottenPhoneNumber", Input.PhoneNumber);
                    return RedirectToAction(nameof(ResetPassword));
                }

                // For more information on how to enable account confirmation and password reset please 
                // visit https://go.microsoft.com/fwlink/?LinkID=532713

                //var callbackUrl = Url.Page(
                //    "/Account/ResetPassword",
                //    pageHandler: null,
                //    values: new { code },
                //    protocol: Request.Scheme);

                //await _emailSender.SendEmailAsync(
                //    Input.PhoneNumber,
                //    "Reset Password",
                //    $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
            }
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            ViewData["ForgottenPhoneNumber"] = _memoryCache.Get("ForgottenPhoneNumber");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM Input)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            Input.PhoneNumber = Input.PhoneNumber.PersianToEnglish();
            Input.Code = Input.Code.PersianToEnglish();
            Input.Password = Input.Password.PersianToEnglish();

            var user = await _userManager.FindByNameAsync(Input.PhoneNumber);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                TempData["msg"] = "کاربری با مشخصات ارسالی شما یافت نشد. |danger";
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }

            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(ResetPasswordConfirmation));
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
