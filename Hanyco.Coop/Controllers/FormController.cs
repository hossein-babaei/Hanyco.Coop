using Hanyco.Coop.Data;
using Hanyco.Coop.Models;
using Helpers;
using MD.PersianDateTime.Standard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Hanyco.Coop.Controllers
{
    [Authorize]
    public class FormController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FormController(ApplicationDbContext context, IEmailSender emailSender, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            db = context;
            _emailSender = emailSender;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize(Roles = "Admin")]
        [Route("{controller}/{action}/{step?}")]
        public async Task<IActionResult> CreateApplicant(int? step)
        {
            var states = await db.State.AsNoTracking().OrderBy(a => a.Name).ToListAsync();

            var model = new CreateApplicantStepOne
            {
                Gender = "آقا",
                MaritalStatus = "مجرد",
                MilitaryServiceStatus = "خدمت کرده است",
                BirthStateId = states.First().Id,
                StateId = states.First().Id
            };

            var cities = await db.City.AsNoTracking().Where(a => a.StateId.Value.Equals(states.First().Id)).OrderBy(a => a.Name).ToListAsync();
            model.CityId = cities.First().Id;
            model.BirthLocation = cities.First().Id;

            ViewData["Cities"] = cities;
            ViewData["States"] = states;

            if (step.HasValue)
                if (Request.Headers["Referer"].Count > 0)
                    ViewBag.step = step.Value;

            if (Request.IsAjaxRequest())
                return PartialView("_CreateApplicant", model);
            else
                return View(model);
        }

        [Route("{controller}/{action}/{step?}")]
        public async Task<IActionResult> Index(int? step)
        {
            var user = await _userManager.GetUserAsync(User);
            var states = await db.State.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
            var data = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(user.Id));
            

            var model = new StepOneVM();

            if (data == null)
            {
                model.Gender = "آقا";
                model.MaritalStatus = "مجرد";
                model.MilitaryServiceStatus = "خدمت کرده است";
                model.PersonnelImage = user.PersonnelImage;
                model.Phonenumber = user.PhoneNumber;
                model.Email = user.Email;
            }
            else
            {
                model.Address = data.Address;
                model.Birthday = new PersianDateTime(data.Birth).ToShortDateString();
                model.BirthLocation = data.BirthLocationId;
                model.FatherName = data.Fathername;
                model.Firstname = user.Firstname;
                model.Gender = data.Gender;
                model.IdentitySerialNumber = data.IdentitySerialNumber;
                model.Lastname = user.Lastname;
                model.MaritalStatus = data.MaritalStatus;
                model.MilitaryServiceStatus = data.MilitaryServiceStatus;
                model.NationalCode = data.NationalCode;
                model.Nationality = data.Nationality;
                model.Phonenumber = string.IsNullOrWhiteSpace(data.Phonenumber) ? user.PhoneNumber : data.Phonenumber;
                model.Religion = data.Religion;
                model.TelNumber = data.TelNumber;
                model.CityId = data.CityId;
                model.BirthStateId = data.BirthStateId;
                model.StateId = data.StateId;
                model.PersonnelImage = user.PersonnelImage;
                model.Email = user.Email;
                model.District = data.District;
                model.Street = data.Street;
                model.Number = data.Number;
                model.ZipCode = data.ZipCode;
            }

            var stateIds = new List<int>();
            if (model.StateId.HasValue)
                stateIds.Add(model.StateId.Value);
            if (model.BirthStateId.HasValue)
                stateIds.Add(model.BirthStateId.Value);

            if (stateIds.Any())
                ViewData["Cities"] = await db.City.AsNoTracking().Where(a => stateIds.Contains(a.StateId.Value)).OrderBy(a => a.Name).ToListAsync();
            else
                ViewData["Cities"] = new List<City>();

            ViewData["States"] = states;

            if (step.HasValue)
                if (Request.Headers["Referer"].Count > 0)
                    ViewBag.step = step.Value;

            if (Request.IsAjaxRequest())
                return PartialView("_FirstStep", model);
            else
                return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UploadPersonnelPic(IFormFile file)
        {
            if (file == null)
                return StatusCode(500);

            string userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (!string.IsNullOrEmpty(user.PersonnelImage))
                Helpers.ImageFileHelper.Delete(_webHostEnvironment.WebRootPath, user.PersonnelImage);

            var uploadResult = Helpers.ImageFileHelper.Save(_webHostEnvironment.WebRootPath, file, userId);

            if (string.IsNullOrEmpty(uploadResult))
                return StatusCode(500);
            else
                user.PersonnelImage = uploadResult;

            var updateResult = await _userManager.UpdateAsync(user);
            if (updateResult.Succeeded)
                return Ok();

            return StatusCode(500);
        }

        [HttpPost]
        public async Task<IActionResult> SaveFirstStep(StepOneVM s)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            string userId = _userManager.GetUserId(User);

            s.NationalCode = s.NationalCode.PersianToEnglish().Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");
            if (await db.ApplicantInfo.AnyAsync(a => a.NationalCode.Equals(s.NationalCode) && !a.UserId.Equals(userId)))
                return BadRequest("کد ملی وارد شده توسط شما، قبلا در سیستم ثبت شده است.");

            s.Phonenumber = s.Phonenumber.PersianToEnglish().Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");
            s.TelNumber = s.TelNumber.PersianToEnglish().Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");
            s.IdentitySerialNumber = s.IdentitySerialNumber.PersianToEnglish().Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");

            //birthday validation
            if (!string.IsNullOrWhiteSpace(s.Birthday))
            {
                if (s.Birthday.Length != 10)
                    return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");
            }
            else
                return BadRequest("لطفا تاریخ تولد را ارسال نمائید.");

            int slashQuantity = 0;
            foreach (var character in s.Birthday)
            {
                if (character == '/')
                    slashQuantity++;
            }

            if (slashQuantity != 2)
                return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");

            var birth = s.Birthday.PersianToEnglish().Split('/');
            int year = Convert.ToInt32(birth[0]);
            int month = Convert.ToInt32(birth[1]);
            int day = Convert.ToInt32(birth[2]);

            if ((year < 1300 || year > 1400) || (month < 1 || month > 12) || (day < 1 || day > 31))
                return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");
            //birthday validation


            bool userInfoHasBeenChanged = false;
            var user = await _userManager.FindByIdAsync(userId);

            if (await db.ApplicantInfo.AnyAsync(a => a.UserId.Equals(userId)))
            {
                var i = await db.ApplicantInfo.SingleAsync(a => a.UserId.Equals(userId));
                i.Address = s.Address;
                i.Birth = new PersianDateTime(year, month, day).ToDateTime();
                i.BirthLocationId = s.BirthLocation.Value;
                i.Fathername = s.FatherName;
                i.Gender = s.Gender;
                i.IdentitySerialNumber = s.IdentitySerialNumber;
                i.MaritalStatus = s.MaritalStatus;
                i.MilitaryServiceStatus = s.MilitaryServiceStatus;
                i.NationalCode = s.NationalCode;
                i.Nationality = s.Nationality;
                i.Phonenumber = s.Phonenumber;
                i.Religion = s.Religion;
                i.TelNumber = s.TelNumber;
                i.LastEdit = DateTime.Now;
                i.CityId = s.CityId.Value;
                i.StateId = s.StateId.Value;
                i.BirthStateId = s.BirthStateId.Value;
                i.District = s.District;
                i.Street = s.Street;
                i.Number = s.Number;
                i.ZipCode = s.ZipCode;
                //if (HttpContext.Request.Form.Files != null && HttpContext.Request.Form.Files.Count > 0)
                //{
                //    Helpers.ImageFileHelper.Delete(_webHostEnvironment.WebRootPath, i.PersonnelImage);
                //    i.PersonnelImage = Helpers.ImageFileHelper.Save(_webHostEnvironment.WebRootPath, HttpContext.Request.Form.Files);
                //}

                if (user.PersonnelImage != null && user.PersonnelImage.Remove(user.PersonnelImage.Length - 4, 4) != i.NationalCode)
                {
                    Helpers.ImageFileHelper.RenameFile(_webHostEnvironment.WebRootPath, user.PersonnelImage, i.NationalCode + user.PersonnelImage.Substring(user.PersonnelImage.Length - 4, 4));
                    user.PersonnelImage = i.NationalCode + user.PersonnelImage.Substring(user.PersonnelImage.Length - 4, 4);
                    userInfoHasBeenChanged = true;
                }

                db.Update(i);
            }
            else
            {
                ApplicantInfo applicantInfo = new()
                {
                    Address = s.Address,
                    Birth = new PersianDateTime(Convert.ToInt32(birth[0]), Convert.ToInt32(birth[1]), Convert.ToInt32(birth[2])).ToDateTime(),
                    BirthLocationId = s.BirthLocation.Value,
                    Fathername = s.FatherName,
                    Gender = s.Gender,
                    IdentitySerialNumber = s.IdentitySerialNumber,
                    MaritalStatus = s.MaritalStatus,
                    MilitaryServiceStatus = s.MilitaryServiceStatus,
                    NationalCode = s.NationalCode,
                    Nationality = s.Nationality,
                    Phonenumber = s.Phonenumber,
                    Religion = s.Religion,
                    TelNumber = s.TelNumber,
                    IsCompleted = false,
                    CityId = s.CityId.Value,
                    UserId = _userManager.GetUserId(User),
                    BirthStateId = s.BirthStateId.Value,
                    StateId = s.StateId.Value,
                    District = s.District,
                    Street = s.Street,
                    Number = s.Number,
                    ZipCode = s.ZipCode,
                    ApplicantStatusId = 1
                };

                if (user.PersonnelImage != null && user.PersonnelImage.Remove(user.PersonnelImage.Length - 4, 4) != applicantInfo.NationalCode)
                {
                    Helpers.ImageFileHelper.RenameFile(_webHostEnvironment.WebRootPath, user.PersonnelImage, applicantInfo.NationalCode + user.PersonnelImage.Substring(user.PersonnelImage.Length - 4, 4));
                    user.PersonnelImage = applicantInfo.NationalCode + user.PersonnelImage.Substring(user.PersonnelImage.Length - 4, 4);
                    userInfoHasBeenChanged = true;
                }

                //applicantInfo.PersonnelImage = Helpers.ImageFileHelper.Save(_webHostEnvironment.WebRootPath, HttpContext.Request.Form.Files);

                db.Add(applicantInfo);
            }

            if (s.Email != user.Email)
            {
                user.Email = s.Email;
                userInfoHasBeenChanged = true;
            }

            if (user.Firstname != s.Firstname)
            {
                user.Firstname = s.Firstname;
                userInfoHasBeenChanged = true;
            }

            if (user.Lastname != s.Lastname)
            {
                user.Lastname = s.Lastname;
                userInfoHasBeenChanged = true;
            }

            try
            {
                await db.SaveChangesAsync();

                HttpContext.Session.SetString("Name", $"{s.Firstname} {s.Lastname}");

                if (userInfoHasBeenChanged)
                    await _userManager.UpdateAsync(user);

                return Json(new { msg = "اطلاعات فردی شما با موفقیت ذخیره شد. لطفا مراحل بعدی را نیز تکمیل نمائید.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> LastStep()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_LastStep", new LastStepVM
            {
                Id = form.Id,
                DetentionHistory = form.DetentionHistory,
                DrivingLicense = string.IsNullOrEmpty(form.DrivingLicense) ? Array.Empty<string>() : form.DrivingLicense.Split(';'),
                HistoryOfMembershipInScientificCenters = form.HistoryOfMembershipInScientificCenters,
                KnowledgeOfTheOrganization = form.KnowledgeOfTheOrganization,
                MissionPreparation = form.MissionPreparation,
                NgoMembershipHistory = form.NgoMembershipHistory,
                PossibilityOfGuarantee = string.IsNullOrEmpty(form.PossibilityOfGuarantee) ? Array.Empty<string>() : form.PossibilityOfGuarantee.Split(';'),
                PossibilityOfPermanentWork = form.PossibilityOfPermanentWork,
                RequestedSalary = form.RequestedSalary.ToString("N0"),
                SpecialDisease = form.SpecialDisease,
                ApplicantAcquaintanceList = await db.Acquaintance.AsNoTracking().Where(a => a.ApplicantId.Equals(form.Id)).Select(a => new ApplicantAcquaintanceListVM
                {
                    AddressOrTel = a.AddressOrTel,
                    Id = a.Id,
                    Duration = a.Duration,
                    FullName = a.FullName,
                    Type = a.Type
                }).ToListAsync()
            });
        }

        [HttpPost]
        public async Task<IActionResult> FinalizeForm(LastStepVM l)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا مقادیر فرم را بررسی و دوباره ارسال کنید. |danger";
                return RedirectToAction("Index", new { step = 7 });
            }

            var form = await db.ApplicantInfo.FindAsync(l.Id);
            if (form == null)
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا دوباره وارد شوید. |danger";
                return RedirectToAction("Index", new { step = 7 });
            }

            if (l.DrivingLicense.Length == 0)
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا یکی از گزینه های گواهینامه را انتخاب نمائید. |danger";
                return RedirectToAction("Index", new { step = 7 });
            }

            l.RequestedSalary = l.RequestedSalary.PersianToEnglish().Replace(",", "");

            if (!l.RequestedSalary.isNumber())
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. حقوق درج شده باید یک عدد باشد. |danger";
                return RedirectToAction("Index", new { step = 7 });
            }

            form.DrivingLicense = "";
            foreach (var item in l.DrivingLicense)
            {
                if (item.Equals(l.DrivingLicense.Last()))
                    form.DrivingLicense += item;
                else
                    form.DrivingLicense += $"{item};";
            }

            form.PossibilityOfGuarantee = "";
            if (l.PossibilityOfGuarantee.Length > 0)
            {
                foreach (var item in l.PossibilityOfGuarantee)
                {
                    if (item.Equals(l.PossibilityOfGuarantee.Last()))
                        form.PossibilityOfGuarantee += item;
                    else
                        form.PossibilityOfGuarantee += $"{item};";
                }
            }

            form.DetentionHistory = l.DetentionHistory;
            form.HistoryOfMembershipInScientificCenters = l.HistoryOfMembershipInScientificCenters;
            form.KnowledgeOfTheOrganization = l.KnowledgeOfTheOrganization;
            form.MissionPreparation = l.MissionPreparation;
            form.NgoMembershipHistory = l.NgoMembershipHistory;
            form.PossibilityOfPermanentWork = l.PossibilityOfPermanentWork;
            form.RequestedSalary = Convert.ToDouble(l.RequestedSalary);
            form.SpecialDisease = l.SpecialDisease;
            form.LastEdit = DateTime.Now;
            form.LastSeen = DateTime.Now;

            db.Update(form);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            //checking Acquaintance
            if (!await db.Acquaintance.AnyAsync(a => a.ApplicantId.Equals(form.Id)))
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا حداقل یک مورد در قسمت آشنایان درج کنید. |danger";
                return RedirectToAction("Index", new { step = 7 });
            }

            //checking steps
            if (await db.FamilyInformation.AsNoTracking().CountAsync(a => a.FormId.Equals(l.Id)) < 2)
            {
                TempData["msg"] = "حداقل دو مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction("Index", new { step = 2 });
            }
            if (!await db.EducationInfo.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction("Index", new { step = 3 });
            }
            //if (!await db.WorkExperience.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            //{
            //    TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
            //    return RedirectToAction("Index", new { step = 4 });
            //}
            //if (!await db.LanguageSkill.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            //{
            //    TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
            //    return RedirectToAction("Index", new { step = 5 });
            //}
            //if (!await db.Skills.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            //{
            //    TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
            //    return RedirectToAction("Index", new { step = 6 });
            //}
            //end of checking steps

            if (!form.IsCompleted)
            {
                form.IsCompleted = true;

                db.Update(form);
                try
                {
                    await db.SaveChangesAsync();

                    //sending email as notification to admin

                    var name = await _userManager.Users.Where(a => a.Id.Equals(form.UserId)).Select(a => new { a.Firstname, a.Lastname }).FirstOrDefaultAsync();
                    await _emailSender.SendEmailAsync(ConfigurationManager.AppSetting["Smtp:AdminNotificationEmail"], "درخواست جدید در همکاری با ما",
                                $"<div dir='rtl'><p>درخواست همکاری توسط {name.Firstname} {name.Lastname}, ثبت شد.</p><p>لطفا اقدامات لازم را انجام دهید.</p></div>");
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Review()
        {
            var data = await db.ApplicantInfo
                .Include(a => a.ApplicationUser)
                .Include(a => a.FamilyInformations)
                .Include(a => a.WorkExperiences)
                .Include(a => a.LanguageSkills)
                .Include(a => a.Skills)
                .Include(a => a.City)
                .Include(a => a.BirthLocation)
                .Include(a => a.ApplicantAcquaintances)
                .Include(a => a.EducationInfos).ThenInclude(a => a.AcademicOrientation).ThenInclude(a => a.FieldOfStudy)
                .Where(a => a.UserId.Equals(_userManager.GetUserId(User)))
                .Select(a => new ReviewVM
                {
                    Address = a.Address,
                    Birthday = new PersianDateTime(a.Birth).ToShortDateString(),
                    BirthLocation = a.BirthLocation.Name,
                    DetentionHistory = a.DetentionHistory,
                    DrivingLicense = a.DrivingLicense,
                    EducationInfos = a.EducationInfos,
                    FamilyInformation = a.FamilyInformations,
                    FatherName = a.Fathername,
                    Firstname = a.ApplicationUser.Firstname,
                    Gender = a.Gender,
                    HistoryOfMembershipInScientificCenters = a.HistoryOfMembershipInScientificCenters,
                    IdentitySerialNumber = a.IdentitySerialNumber,
                    KnowledgeOfTheOrganization = a.KnowledgeOfTheOrganization,
                    LanguageSkills = a.LanguageSkills,
                    Lastname = a.ApplicationUser.Lastname,
                    MaritalStatus = a.MaritalStatus,
                    MilitaryServiceStatus = a.MilitaryServiceStatus,
                    MissionPreparation = a.MissionPreparation,
                    NationalCode = a.NationalCode,
                    Nationality = a.Nationality,
                    NgoMembershipHistory = a.NgoMembershipHistory,
                    Phonenumber = a.Phonenumber,
                    PossibilityOfGuarantee = a.PossibilityOfGuarantee,
                    PossibilityOfPermanentWork = a.PossibilityOfPermanentWork,
                    Religion = a.Religion,
                    RequestedSalary = a.RequestedSalary,
                    Skills = a.Skills,
                    SpecialDisease = a.SpecialDisease,
                    TelNumber = a.TelNumber,
                    WorkExperiences = a.WorkExperiences,
                    City = a.City.Name,
                    LastEdit = new PersianDateTime(a.LastEdit),
                    IsCompleted = a.IsCompleted,
                    ApplicantAcquaintances = a.ApplicantAcquaintances,
                    District = a.District,
                    ZipCode = a.ZipCode,
                    Number = a.Number,
                    Street = a.Street,
                    Email = a.ApplicationUser.Email,
                    ApplicantStatus = a.ApplicantStatusId
                }).SingleOrDefaultAsync();

            if (data == null || !data.IsCompleted) return RedirectToAction(nameof(Index));

            return View(data);
        }

        [HttpPost]
        public async Task<JsonResult> GetCities(int stateId)
        {
            return Json(await db.City.AsNoTracking().Where(a => a.StateId.Equals(stateId)).Select(a => new { a.Id, a.Name }).ToListAsync());
        }

        #region FamilyInformation
        [HttpPost]
        public async Task<IActionResult> FamilyInformation()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_FamilyInformation", await db.FamilyInformation.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Firstname).ThenBy(a => a.Lastname).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateFamilyInformation()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            return PartialView("~/Views/Form/Create/FamilyInformation.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateFamilyInformation(FamilyInformation input, string dateString)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            if (!input.Relationship.Contains("فرزند") && string.IsNullOrWhiteSpace(input.Job))
                return BadRequest("اطلاعات فرم ناقص است. لطفا شغل را پر کنید.");

            //birthday validation
            if (!string.IsNullOrWhiteSpace(dateString))
            {
                if (dateString.Length != 10)
                    return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");
            }
            else
                return BadRequest("لطفا تاریخ تولد را ارسال نمائید.");

            int slashQuantity = 0;
            foreach (var character in dateString)
            {
                if (character == '/')
                    slashQuantity++;
            }

            if (slashQuantity != 2)
                return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");

            var birth = dateString.PersianToEnglish().Split('/');
            int year = Convert.ToInt32(birth[0]);
            int month = Convert.ToInt32(birth[1]);
            int day = Convert.ToInt32(birth[2]);

            if ((year < 1300 || year > 1400) || (month < 1 || month > 12) || (day < 1 || day > 31))
                return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");
            //birthday validation

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            input.Education = input.Education.Replace("0", "");

            input.Birth = new PersianDateTime(year, month, day).ToDateTime();

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_FamilyInformation", await db.FamilyInformation.AsNoTracking().Where(a => a.FormId.Equals(input.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditFamilyInformation(int id)
        {
            return PartialView("~/Views/Form/Edit/FamilyInformation.cshtml", await db.FamilyInformation.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditFamilyInformation(FamilyInformation input, string dateString)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            if (!input.Relationship.Contains("فرزند") && string.IsNullOrWhiteSpace(input.Job))
                return BadRequest("اطلاعات فرم ناقص است. لطفا شغل را پر کنید.");

            //birthday validation
            if (!string.IsNullOrWhiteSpace(dateString))
            {
                if (dateString.Length != 10)
                    return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");
            }
            else
                return BadRequest("لطفا تاریخ تولد را ارسال نمائید.");

            int slashQuantity = 0;
            foreach (var character in dateString)
            {
                if (character == '/')
                    slashQuantity++;
            }

            if (slashQuantity != 2)
                return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");

            var birth = dateString.PersianToEnglish().Split('/');
            int year = Convert.ToInt32(birth[0]);
            int month = Convert.ToInt32(birth[1]);
            int day = Convert.ToInt32(birth[2]);

            if ((year < 1300 || year > 1400) || (month < 1 || month > 12) || (day < 1 || day > 31))
                return BadRequest("تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd");
            //birthday validation

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            var date = dateString.PersianToEnglish().Split('/');
            input.Birth = new PersianDateTime(year, month, day).ToDateTime();

            var item = await db.FamilyInformation.FindAsync(input.Id);
            item.Education = input.Education.Replace("0", ""); ;
            item.Firstname = input.Firstname;
            item.Job = input.Job;
            item.Lastname = input.Lastname;
            item.Relationship = input.Relationship;
            item.Birth = input.Birth;

            db.Update(item);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_FamilyInformation", await db.FamilyInformation.AsNoTracking().Where(a => a.FormId.Equals(item.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFamilyInformation(int id)
        {
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));
            var item = await db.FamilyInformation.SingleOrDefaultAsync(a => a.FormId.Equals(applicantInfo.Id) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                return Json(new { msg = "عملیات موفقیت آمیز بود.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region EducationInformation
        [HttpPost]
        public async Task<IActionResult> EducationInformation()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            var data = await db.EducationInfo.Where(a => a.FormId.Equals(form.Id)).Include(a => a.AcademicOrientation).Include(a => a.FieldOfStudy).OrderBy(a => a.Date).ToListAsync();
            return PartialView("_EducationInformation", data);
        }

        [HttpGet]
        public async Task<IActionResult> CreateEducationInformation()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;

            var fields = await db.FieldOfStudy.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
            //ViewData["AcademicOrientations"] = await db.AcademicOrientation.AsNoTracking().Where(a => a.FieldOfStudyId.Equals(fields.First().Id)).OrderBy(a => a.Name).ToListAsync();
            ViewData["FieldOfStudies"] = fields;
            return PartialView("~/Views/Form/Create/EducationInformation.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateEducationInformation(EducationInfo input, string dateString)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            var date = dateString.PersianToEnglish().Split('/');
            input.Date = new PersianDateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2])).ToDateTime();

            if (applicantInfo.Birth.Year >= input.Date.Year)
                return BadRequest(".سال اخذ مدرک تحصیلی باید از سال تولد بیشتر باشد");

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_EducationInformation", await db.EducationInfo.Where(a => a.FormId.Equals(input.FormId)).Include(a => a.AcademicOrientation).Include(a => a.FieldOfStudy).OrderBy(a => a.Date).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditEducationInformation(int id)
        {
            var item = await db.EducationInfo.FindAsync(id);
            ViewData["FieldOfStudies"] = await db.FieldOfStudy.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
            ViewData["AcademicOrientations"] = await db.AcademicOrientation.AsNoTracking().Where(a => a.FieldOfStudyId.Equals(item.FieldOfStudyId)).OrderBy(a => a.Name).ToListAsync();
            return PartialView("~/Views/Form/Edit/EducationInformation.cshtml", item);
        }

        [HttpPost]
        public async Task<IActionResult> EditEducationInformation(EducationInfo input, string dateString)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            var date = dateString.PersianToEnglish().Split('/');
            input.Date = new PersianDateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2])).ToDateTime();

            if (applicantInfo.Birth.Year >= input.Date.Year)
                return BadRequest(".سال اخذ مدرک تحصیلی باید از سال تولد بیشتر باشد");

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            var item = await db.EducationInfo.FindAsync(input.Id);
            item.AcademicOrientationId = input.AcademicOrientationId;
            item.AverageScore = input.AverageScore;
            item.Date = input.Date;
            item.EducationLevel = input.EducationLevel;
            item.FieldOfStudyId = input.FieldOfStudyId;
            item.Location = input.Location;

            db.Update(item);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_EducationInformation", await db.EducationInfo.Where(a => a.FormId.Equals(item.FormId)).Include(a => a.AcademicOrientation).Include(a => a.FieldOfStudy).OrderBy(a => a.Date).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEducationInformation(int id)
        {
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));
            var item = await db.EducationInfo.SingleOrDefaultAsync(a => a.FormId.Equals(applicantInfo.Id) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                return Json(new { msg = "عملیات موفقیت آمیز بود.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetOrientations(int fieldId)
        {
            return Json(await db.AcademicOrientation.AsNoTracking().Where(a => a.FieldOfStudyId.Equals(fieldId)).Select(a => new { a.Id, a.Name }).ToListAsync());
        }
        #endregion

        #region WorkExprience
        [HttpPost]
        public async Task<IActionResult> WorkExprience()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_WorkExprience", await db.WorkExperience.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateWorkExprience()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;

            return PartialView("~/Views/Form/Create/WorkExprience.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkExprience(WorkExperienceVM input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");


            input.Salary = input.Salary.PersianToEnglish().Replace(",", "");

            if (!input.Salary.isNumber())
                return BadRequest("حقوق درج شده باید یک عدد باشد.");


            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(new WorkExperience
            {
                CompanyName = input.CompanyName,
                DurationOfEmployment = input.DurationOfEmployment,
                Salary = Convert.ToDouble(input.Salary),
                FormId = input.FormId,
                OrganizationalPosition = input.OrganizationalPosition,
                Tel = input.Tel,
                TerminationReasons = input.TerminationReasons
            });
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_WorkExprience", await db.WorkExperience.AsNoTracking().Where(a => a.FormId.Equals(input.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditWorkExprience(int id)
        {
            WorkExperienceVM data = await db.WorkExperience.Where(a => a.Id == id).Select(a => new WorkExperienceVM
            {
                CompanyName = a.CompanyName,
                OrganizationalPosition = a.OrganizationalPosition,
                Id = a.Id,
                Tel = a.Tel,
                Salary = String.Format("{0:n0}", a.Salary),

                TerminationReasons = a.TerminationReasons,
                DurationOfEmployment = a.DurationOfEmployment
            }).FirstOrDefaultAsync();

            return PartialView("~/Views/Form/Edit/WorkExprience.cshtml", data);
        }

        [HttpPost]
        public async Task<IActionResult> EditWorkExprience(WorkExperienceVM input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");


            input.Salary = input.Salary.PersianToEnglish().Replace(",", "");

            if (!input.Salary.isNumber())
                return BadRequest("حقوق درج شده باید یک عدد باشد.");


            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            var item = await db.WorkExperience.FindAsync(input.Id);
            item.CompanyName = input.CompanyName;
            item.DurationOfEmployment = input.DurationOfEmployment;
            item.OrganizationalPosition = input.OrganizationalPosition;
            item.Salary = Convert.ToDouble(input.Salary);
            item.Tel = input.Tel;
            item.TerminationReasons = input.TerminationReasons;

            db.Update(item);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_WorkExprience", await db.WorkExperience.AsNoTracking().Where(a => a.FormId.Equals(item.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteWorkExprience(int id)
        {
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));
            var item = await db.WorkExperience.SingleOrDefaultAsync(a => a.FormId.Equals(applicantInfo.Id) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                return Json(new { msg = "عملیات موفقیت آمیز بود.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region LanguageSkill
        [HttpPost]
        public async Task<IActionResult> LanguageSkill()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_LanguageSkill", await db.LanguageSkill.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateLanguageSkill()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            return PartialView("~/Views/Form/Create/LanguageSkill.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateLanguageSkill(LanguageSkill input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_LanguageSkill", await db.LanguageSkill.AsNoTracking().Where(a => a.FormId.Equals(input.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditLanguageSkill(int id)
        {
            return PartialView("~/Views/Form/Edit/LanguageSkill.cshtml", await db.LanguageSkill.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditLanguageSkill(LanguageSkill input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            var item = await db.LanguageSkill.FindAsync(input.Id);
            item.LanguageName = input.LanguageName;
            item.ReadingSkill = input.ReadingSkill;
            item.SpeakingSkill = input.SpeakingSkill;
            item.StudyLocation = input.StudyLocation;
            item.WritingSkill = input.WritingSkill;

            db.Update(item);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_LanguageSkill", await db.LanguageSkill.AsNoTracking().Where(a => a.FormId.Equals(item.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLanguageSkill(int id)
        {
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));
            var item = await db.LanguageSkill.SingleOrDefaultAsync(a => a.FormId.Equals(applicantInfo.Id) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                return Json(new { msg = "عملیات موفقیت آمیز بود.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Skills
        [HttpPost]
        public async Task<IActionResult> Skills()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_Skills", await db.Skills.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateSkill()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            return PartialView("~/Views/Form/Create/Skill.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateSkill(Skills input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_Skills", await db.Skills.AsNoTracking().Where(a => a.FormId.Equals(input.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditSkill(int id)
        {
            return PartialView("~/Views/Form/Edit/Skill.cshtml", await db.Skills.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditSkill(Skills input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            var item = await db.Skills.FindAsync(input.Id);
            item.StudyLocation = input.StudyLocation;
            item.SkillName = input.SkillName;
            item.SkillLevel = input.SkillLevel;

            db.Update(item);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_Skills", await db.Skills.AsNoTracking().Where(a => a.FormId.Equals(item.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));
            var item = await db.Skills.SingleOrDefaultAsync(a => a.FormId.Equals(applicantInfo.Id) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                return Json(new { msg = "عملیات موفقیت آمیز بود.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region ApplicantAcquaintance
        [HttpPost]
        public async Task<IActionResult> ApplicantAcquaintance()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_ApplicantAcquaintance", await db.Acquaintance.AsNoTracking().Where(a => a.ApplicantId.Equals(form.Id)).OrderByDescending(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateApplicantAcquaintance()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            return PartialView("~/Views/Form/Create/ApplicantAcquaintance.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplicantAcquaintance(CreateApplicantAcquaintanceVM input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.ApplicantId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(new ApplicantAcquaintances
            {
                AddressOrTel = input.AddressOrTel,
                ApplicantId = input.ApplicantId,
                Duration = input.Duration,
                FullName = input.FullName,
                Type = input.Type
            });
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_ApplicantAcquaintance", await db.Acquaintance.AsNoTracking().Where(a => a.ApplicantId.Equals(input.ApplicantId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditApplicantAcquaintance(int id)
        {
            return PartialView("~/Views/Form/Edit/ApplicantAcquaintance.cshtml", await db.Acquaintance.Select(a => new EditApplicantAcquaintanceVM
            {
                AddressOrTel = a.AddressOrTel,
                ApplicantId = a.ApplicantId,
                Duration = a.Duration,
                Type = a.Type,
                FullName = a.FullName,
                Id = a.Id
            }).FirstOrDefaultAsync(a => a.Id.Equals(id)));
        }

        [HttpPost]
        public async Task<IActionResult> EditApplicantAcquaintance(EditApplicantAcquaintanceVM input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.ApplicantId) && a.UserId.Equals(_userManager.GetUserId(User)));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            var item = await db.Acquaintance.FindAsync(input.Id);
            item.AddressOrTel = input.AddressOrTel;
            item.Duration = input.Duration;
            item.FullName = input.FullName;
            item.Type = input.Type;

            db.Update(item);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_ApplicantAcquaintance", await db.Acquaintance.AsNoTracking().Where(a => a.ApplicantId.Equals(item.ApplicantId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteApplicantAcquaintance(int id)
        {
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));
            var item = await db.Acquaintance.SingleOrDefaultAsync(a => a.ApplicantId.Equals(applicantInfo.Id) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                return Json(new { msg = "عملیات موفقیت آمیز بود.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
