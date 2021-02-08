using Hanyco.Coop.Data;
using Hanyco.Coop.Models;
using Helpers;
using MD.PersianDateTime.Standard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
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

        public FormController(ApplicationDbContext context, IEmailSender emailSender, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _emailSender = emailSender;
            _userManager = userManager;
        }

        [Route("{controller}/{action}/{step?}")]
        public async Task<IActionResult> Index(int? step)
        {
            var user = await _userManager.GetUserAsync(User);
            var data = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(user.Id));

            var model = new StepOneVM();

            if (data == null)
            {
                model.Firstname = user.Firstname;
                model.Lastname = user.Lastname;
                model.Gender = true;
                model.MaritalStatus = false;
            }
            else
            {
                model.Address = data.Address;
                model.Birthday = new PersianDateTime(data.Birth).ToShortDateString();
                model.BirthLocation = data.BirthLocation;
                model.FatherName = data.Fathername;
                model.Firstname = data.Firstname;
                model.Gender = data.Gender;
                model.IdentitySerialNumber = data.IdentitySerialNumber;
                model.Lastname = data.Lastname;
                model.MaritalStatus = data.MaritalStatus;
                model.MilitaryServiceStatus = data.MilitaryServiceStatus;
                model.NationalCode = data.NationalCode;
                model.Nationality = data.Nationality;
                model.Phonenumber = data.Phonenumber;
                model.Religion = data.Religion;
                model.TelNumber = data.TelNumber;
            }

            if (step.HasValue)
                if (Request.Headers["Referer"].Count > 0)
                    ViewBag.step = step.Value;

            if (Request.IsAjaxRequest())
                return PartialView("_FirstStep", model);
            else
                return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveFirstStep(StepOneVM s)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            string userId = _userManager.GetUserId(User);

            s.NationalCode = s.NationalCode.PersianToEnglish();
            if (await db.ApplicantInfo.AnyAsync(a => a.NationalCode.Equals(s.NationalCode) && !a.UserId.Equals(userId)))
                return BadRequest("کد ملی وارد شده توسط شما، قبلا در سیستم ثبت شده است.");

            s.Phonenumber = s.Phonenumber.PersianToEnglish();
            s.TelNumber = s.TelNumber.PersianToEnglish();
            s.IdentitySerialNumber = s.IdentitySerialNumber.PersianToEnglish();
            var birth = s.Birthday.PersianToEnglish().Split('/');

            if (await db.ApplicantInfo.AnyAsync(a => a.UserId.Equals(userId)))
            {
                var i = await db.ApplicantInfo.SingleAsync(a => a.UserId.Equals(userId));
                i.Address = s.Address;
                i.Birth = new PersianDateTime(Convert.ToInt32(birth[0]), Convert.ToInt32(birth[1]), Convert.ToInt32(birth[2])).ToDateTime();
                i.BirthLocation = s.BirthLocation;
                i.Fathername = s.FatherName;
                i.Firstname = s.Firstname;
                i.Gender = s.Gender;
                i.IdentitySerialNumber = s.IdentitySerialNumber;
                i.Lastname = s.Lastname;
                i.MaritalStatus = s.MaritalStatus;
                i.MilitaryServiceStatus = s.MilitaryServiceStatus;
                i.NationalCode = s.NationalCode;
                i.Nationality = s.Nationality;
                i.Phonenumber = s.Phonenumber;
                i.Religion = s.Religion;
                i.TelNumber = s.TelNumber;
                i.LastEdit = DateTime.Now;

                db.Update(i);
            }
            else
            {
                db.Add(new ApplicantInfo
                {
                    Address = s.Address,
                    Birth = new PersianDateTime(Convert.ToInt32(birth[0]), Convert.ToInt32(birth[1]), Convert.ToInt32(birth[2])).ToDateTime(),
                    BirthLocation = s.BirthLocation,
                    Fathername = s.FatherName,
                    Firstname = s.Firstname,
                    Gender = s.Gender,
                    IdentitySerialNumber = s.IdentitySerialNumber,
                    Lastname = s.Lastname,
                    MaritalStatus = s.MaritalStatus,
                    MilitaryServiceStatus = s.MilitaryServiceStatus,
                    NationalCode = s.NationalCode,
                    Nationality = s.Nationality,
                    Phonenumber = s.Phonenumber,
                    Religion = s.Religion,
                    TelNumber = s.TelNumber,
                    IsCompleted = false,
                    UserId = _userManager.GetUserId(User)
                });
            }

            try
            {
                await db.SaveChangesAsync();
                return Json(new { msg = "اطلاعات فردی شما با موفقیت ذخیره شد. لطفا مراحل بعدی را نیز تکمیل نمائید.", status = "success" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> FamilyInformation()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_FamilyInformation", await db.FamilyInformation.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Firstname).ThenBy(a => a.Lastname).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> EducationInformation()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_EducationInformation", await db.EducationInfo.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Date).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> WorkExprience()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_WorkExprience", await db.WorkExperience.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> LanguageSkill()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_LanguageSkill", await db.LanguageSkill.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Skills()
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(User)));

            if (form == null) return NotFound();

            return PartialView("_Skills", await db.Skills.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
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
                FamiliarPeopleNames = form.FamiliarPeopleNames,
                HistoryOfMembershipInScientificCenters = form.HistoryOfMembershipInScientificCenters,
                KnowledgeOfTheOrganization = form.KnowledgeOfTheOrganization,
                MissionPreparation = form.MissionPreparation,
                NgoMembershipHistory = form.NgoMembershipHistory,
                PossibilityOfGuarantee = string.IsNullOrEmpty(form.PossibilityOfGuarantee) ? Array.Empty<string>() : form.PossibilityOfGuarantee.Split(';'),
                PossibilityOfPermanentWork = form.PossibilityOfPermanentWork,
                RequestedSalary = form.RequestedSalary,
                SpecialDisease = form.SpecialDisease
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

            if (l.DrivingLicense.Length == 0) {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا یکی از گزینه های گواهینامه را انتخاب نمائید. |danger";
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
            form.FamiliarPeopleNames = l.FamiliarPeopleNames;
            form.HistoryOfMembershipInScientificCenters = l.HistoryOfMembershipInScientificCenters;
            form.KnowledgeOfTheOrganization = l.KnowledgeOfTheOrganization;
            form.MissionPreparation = l.MissionPreparation;
            form.NgoMembershipHistory = l.NgoMembershipHistory;
            form.PossibilityOfPermanentWork = l.PossibilityOfPermanentWork;
            form.RequestedSalary = l.RequestedSalary;
            form.SpecialDisease = form.SpecialDisease;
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

            //checking steps
            if (!await db.FamilyInformation.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction("Index", new { step = 2 });
            }
            if (!await db.EducationInfo.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction("Index", new { step = 3 });
            }
            if (!await db.WorkExperience.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction("Index", new { step = 4 });
            }
            if (!await db.LanguageSkill.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction("Index", new { step = 5 });
            }
            if (!await db.Skills.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction("Index", new { step = 6 });
            }
            //end of checking steps

            if (!form.IsCompleted)
            {
                form.IsCompleted = true;

                db.Update(form);
                try
                {
                    await db.SaveChangesAsync();
                    await _emailSender.SendEmailAsync(User.Identity.Name, "همکاری با هامون نایزه",
                                "<div dir='rtl'><p>تمامی اطلاعات شما با موفقیت ثبت و دریافت گردید. پس از بررسی در صورت لزوم با شما تماس گرفته خواهد شد.</p><p>با تشکر.</p></div>");
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateFamilyInformation()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            return PartialView("~/Views/Form/Create/FamilyInformation.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateFamilyInformation(FamilyInformation input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            if (!await db.ApplicantInfo.AnyAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User))))
                return NotFound();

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

        [HttpPost]
        public async Task<IActionResult> DeleteFamilyInformation(int id)
        {
            var formId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            var item = await db.FamilyInformation.SingleOrDefaultAsync(a => a.FormId.Equals(formId) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);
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

        [HttpGet]
        public IActionResult CreateEducationInformation()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            return PartialView("~/Views/Form/Create/EducationInformation.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateEducationInformation(EducationInfo input, string dateString)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            if (!await db.ApplicantInfo.AnyAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User))))
                return NotFound();

            var date = dateString.PersianToEnglish().Split('/');
            input.Date = new PersianDateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2])).ToDateTime();

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                return PartialView("_EducationInformation", await db.EducationInfo.AsNoTracking().Where(a => a.FormId.Equals(input.FormId)).ToListAsync());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEducationInformation(int id)
        {
            var formId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            var item = await db.EducationInfo.SingleOrDefaultAsync(a => a.FormId.Equals(formId) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);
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

        [HttpGet]
        public IActionResult CreateWorkExprience()
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            return PartialView("~/Views/Form/Create/WorkExprience.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkExprience(WorkExperience input)
        {
            if (!ModelState.IsValid)
                return BadRequest("اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید.");

            if (!await db.ApplicantInfo.AnyAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User))))
                return NotFound();

            db.Add(input);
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

        [HttpPost]
        public async Task<IActionResult> DeleteWorkExprience(int id)
        {
            var formId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            var item = await db.WorkExperience.SingleOrDefaultAsync(a => a.FormId.Equals(formId) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);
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

            if (!await db.ApplicantInfo.AnyAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User))))
                return NotFound();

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

        [HttpPost]
        public async Task<IActionResult> DeleteLanguageSkill(int id)
        {
            var formId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            var item = await db.LanguageSkill.SingleOrDefaultAsync(a => a.FormId.Equals(formId) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);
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

            if (!await db.ApplicantInfo.AnyAsync(a => a.Id.Equals(input.FormId) && a.UserId.Equals(_userManager.GetUserId(User))))
                return NotFound();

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

        [HttpPost]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            var formId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(_userManager.GetUserId(User))).Id;
            var item = await db.Skills.SingleOrDefaultAsync(a => a.FormId.Equals(formId) && a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);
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
    }
}
