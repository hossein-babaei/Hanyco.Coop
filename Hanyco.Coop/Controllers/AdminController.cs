using Hanyco.Coop.Data;
using Hanyco.Coop.Models;
using Helpers;
using MD.PersianDateTime.Standard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using ApplicantStatus = Hanyco.Coop.Data.ApplicantStatus;

namespace Hanyco.Coop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IMemoryCache _memoryCache;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment, IMemoryCache memoryCache)
        {
            db = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _memoryCache = memoryCache;
        }

        public async Task<IActionResult> Index(int p = 1, bool resetFilter = false, bool tabChanged = false, int status = 0)
        {
            ViewData["StatusList"] = await db.ApplicantStatus.AsNoTracking().Where(a => !a.IsDisabled).OrderByDescending(a => a.IsSystemic).ThenBy(a => a.Id).ToListAsync();

            if (_memoryCache.TryGetValue($"{User.Identity.Name}-SearchFilter", out AdminPageSearchModel searchFilter))
            {
                if (resetFilter)
                {
                    _memoryCache.Remove($"{User.Identity.Name}-SearchFilter");
                    searchFilter = null;
                }
            }
            ViewData["SearchFilter"] = searchFilter;

            var admins = await _userManager.GetUsersInRoleAsync("Admin");

            if (searchFilter is not null)
            {
                var dateLimitArr = searchFilter.DateLimit.PersianToEnglish().Split('/');
                int year = Convert.ToInt32(dateLimitArr[0]);
                int month = Convert.ToInt32(dateLimitArr[1]);
                int day = Convert.ToInt32(dateLimitArr[2]);

                if (tabChanged && status != searchFilter.Status)
                    searchFilter.Status = status;

                ViewData["Status"] = searchFilter.Status;
                var data = await SearchingApplication(admins, searchFilter.SearchBy, searchFilter.Key, p, searchFilter.Status, new PersianDateTime(year, month, day).ToDateTime());

                return View(data);
            }
            else
            {
                ViewData["Status"] = status;
                var data = await SearchingApplication(admins, "", "", p, status, null); //await db.ApplicationUser.Where(a => !admins.Select(ad => ad.Id).Contains(a.Id)).Include(a => a.ApplicantInfo).OrderByDescending(a => a.RegisterDate).ToPagedListAsync(p, 25);
                if (Request.IsAjaxRequest() && !resetFilter)
                    return PartialView("_SearchUsers", data);
                else
                    return View(data);
            }
        }


        public async Task<IActionResult> ExportExcel(int status)
        {
            string handle = Guid.NewGuid().ToString();
            var searchBy = "";
            var key = "";
            var searchFilter = _memoryCache.Get<AdminPageSearchModel>($"{User.Identity.Name}-SearchFilter");

            if (searchFilter != null)
            {
                searchBy = searchFilter.SearchBy;
                key = searchFilter.Key;

                ViewBag.key = key;
                ViewBag.searchBy = searchBy;
            }
            var data = db.ApplicantInfo.Where(a => status == 0 || a.ApplicantStatusId == status)
            .Include(a => a.ApplicationUser)
            .Include(a => a.FamilyInformations)
            .Include(a => a.WorkExperiences)
            .Include(a => a.LanguageSkills)
            .Include(a => a.Skills)
            .Include(a => a.City)
            .Include(a => a.BirthLocation)
            .Include(a => a.ApplicantAcquaintances)
            .Include(a => a.EducationInfos).ThenInclude(a => a.AcademicOrientation).ThenInclude(a => a.FieldOfStudy)
            .Select(a => new ReviewVM
            {
                RequestId = a.Id,
                Address = a.Address,
                Birthday = a.Birth.ToShortDateString(),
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
            }).AsQueryable();

            data = searchBy switch
            {
                "Mobile" => data.Where(a => a.Phonenumber.Contains(key)),
                "Name" => data.Where(a => a.Firstname.Contains(key) || a.Lastname.Contains(key)),
                "NationalId" => data.Where(a => a.NationalCode.Contains(key)),
                "Skill" => data.Where(d => d.Skills.Any(o => o.SkillName.Contains(key))),
                "FieldOfStudyId" => data.Where(d => d.EducationInfos.Any(o => o.FieldOfStudy.Name.Contains(key))),
                "AcademicOrientationId" => data.Where(d => d.EducationInfos.Any(o => o.AcademicOrientation.Name.Contains(key))),
                "WorkExperiance" => data.Where(a => a.WorkExperiences.Any(o => o.OrganizationalPosition.Contains(key) || o.CompanyName.Contains(key))),
                _ => data.Where(a => true)
            };

            var workbook = Helpers.Excel.ExportToExcel(await data.ToListAsync());
            using MemoryStream memoryStream = new MemoryStream();

            workbook.SaveAs(memoryStream);
            //memoryStream.Position = 0;
            //TempData[handle] = memoryStream.ToArray();

            // Note we are returning a filename as well as the handle
            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TestReportOutput.xlsx");
        }


        [HttpPost]
        public async Task<IActionResult> SearchUsers(AdminPageSearchModel input, int? p)
        {
            var dateLimitArr = input.DateLimit.PersianToEnglish().Split('/');
            int year = Convert.ToInt32(dateLimitArr[0]);
            int month = Convert.ToInt32(dateLimitArr[1]);
            int day = Convert.ToInt32(dateLimitArr[2]);

            if ((year < 1300 || year > 1420) || (month < 1 || month > 12) || (day < 1 || day > 31))
            {
                TempData["msg"] = "تاریخ وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            var dateLimit = new PersianDateTime(year, month, day).ToDateTime();

            ViewData["Status"] = input.Status;

            var searchFilter = _memoryCache.Get<AdminPageSearchModel>($"{User.Identity.Name}-SearchFilter");

            if (input.Key == null && (searchFilter != null && searchFilter.Key != null))
            {
                input.Key = searchFilter.Key;
                input.SearchBy = searchFilter.SearchBy;
            }
            else
                _memoryCache.Set($"{User.Identity.Name}-SearchFilter", input, DateTimeOffset.Now.AddMinutes(20));

            if (p == null) p = 1;

            ViewData["SearchFilter"] = input;

            var admins = await _userManager.GetUsersInRoleAsync("Admin");

            var data = await SearchingApplication(admins, input.SearchBy, input.Key, p, input.Status, dateLimit);

            return PartialView("_SearchUsers", data);
        }

        private async Task<IPagedList<ApplicationUser>> SearchingApplication(IList<ApplicationUser> admins, string searchBy, string key, int? p, int status, DateTime? dateLimit)
        {
            if (!dateLimit.HasValue)
                dateLimit = DateTime.Now.AddMonths(-6);

            var data = db.ApplicationUser.Where(a => !admins.Select(ad => ad.Id).Contains(a.Id))
                .Include(a => a.ApplicantInfo).ThenInclude(a => a.ApplicantStatusRelation)
                .Include(a => a.ApplicantInfo).ThenInclude(a => a.Skills)
                .Include(a => a.ApplicantInfo).ThenInclude(a => a.EducationInfos).ThenInclude(a => a.AcademicOrientation)
                .Include(a => a.ApplicantInfo).ThenInclude(a => a.WorkExperiences)
                .Where(a => a.RegisterDate >= dateLimit).AsQueryable();

            if (!string.IsNullOrEmpty(key))
                data = searchBy switch
                {
                    "Mobile" => data.Where(a => a.PhoneNumber.Contains(key)),
                    "Name" => data.Where(a => a.Firstname.Contains(key) || a.Lastname.Contains(key)),
                    "NationalId" => data.Where(a => a.ApplicantInfo.NationalCode.Contains(key)),
                    "Skill" => data.Where(d => d.ApplicantInfo.Skills.Any(o => o.SkillName.Contains(key))),
                    "FieldOfStudyId" => data.Where(d => d.ApplicantInfo.EducationInfos.Any(o => o.FieldOfStudy.Name.Contains(key))),
                    "AcademicOrientationId" => data.Where(d => d.ApplicantInfo.EducationInfos.Any(o => o.AcademicOrientation.Name.Contains(key))),
                    "WorkExperiance" => data.Where(a => a.ApplicantInfo.WorkExperiences.Any(o => o.OrganizationalPosition.Contains(key) || o.CompanyName.Contains(key))),
                    _ => data.Where(a => true)
                };

            if (status != 0)
                data = data.Where(a => a.ApplicantInfo.ApplicantStatusId == status);

            return await data.OrderByDescending(a => a.RegisterDate).ToPagedListAsync(p, 10);
        }

        [HttpPost]
        public async Task<JsonResult> GetApplicantStatusInfo(int id)
        {
            var applicant = await db.ApplicantInfo.AsNoTracking().Where(a => a.Id.Equals(id))
                .Select(a => new
                {
                    Id = a.ApplicantStatusId,
                    Date = a.LastEditByAdmin.HasValue ? new PersianDateTime(a.LastEditByAdmin.Value).ToShortDateTimeString() : "",
                    Note = a.Note
                }).FirstAsync();

            return Json(applicant);
        }

        [HttpPost]
        public async Task<JsonResult> SaveApplicantStatusOpration(int opType, string note, int applicantId)
        {
            string message = "عملیات با موفقیت انجام شد.", status = "success";

            var applicant = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(applicantId));

            applicant.ApplicantStatusId = opType;
            applicant.Note = note;
            applicant.LastEditByAdmin = DateTime.Now;

            try
            {
                await db.SaveChangesAsync();
                return Json(new { message, status });
            }
            catch (Exception e)
            {
                message = e.Message;
                status = "danger";
                return Json(new { message, status });
            }
        }

        [Route("{controller}/{action}/{userId?}")]
        public async Task<IActionResult> DeleteApplicant(string userId)
        {
            var u = await _userManager.FindByIdAsync(userId);

            if (u == null)
                return NotFound();

            db.ApplicationUser.Remove(u);
            _ = await db.SaveChangesAsync();

            TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            return RedirectToAction(nameof(Index));
        }

        [Route("{controller}/{action}/{userId?}")]
        public async Task<IActionResult> ArchiveApplicant(string userId)
        {
            var u = await db.ApplicantInfo.FirstOrDefaultAsync(o => o.UserId == userId);

            if (u == null)
                return NotFound();

            u.ApplicantStatusId = 2;

            _ = await db.SaveChangesAsync();

            TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            return RedirectToAction(nameof(Index));
        }

        [Route("{controller}/{action}/{userId?}")]
        public async Task<IActionResult> UnArchiveApplicant(string userId)
        {
            var u = await db.ApplicantInfo.FirstOrDefaultAsync(o => o.UserId == userId);

            if (u == null)
                return NotFound();
            if (u.ApplicantStatusId == 2)
                u.ApplicantStatusId = 1;

            _ = await db.SaveChangesAsync();

            TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            return RedirectToAction(nameof(Index));
        }

        [Route("{controller}/{action}/{userId?}")]
        public async Task<IActionResult> FirstStep(string userId)
        {
            var model = new CreateApplicantStepOne();

            var states = await db.State.AsNoTracking().OrderBy(a => a.Name).ToListAsync();

            if (string.IsNullOrEmpty(userId))
            {
                model.Gender = "آقا";
                model.MaritalStatus = "مجرد";
                model.MilitaryServiceStatus = "خدمت کرده است";
            }
            else
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null)
                    return NotFound();

                model.UserId = userId;

                var applicantInfo = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(userId));

                if (applicantInfo == null)
                {
                    model.Firstname = user.Firstname;
                    model.Lastname = user.Lastname;
                    model.Gender = "آقا";
                    model.MaritalStatus = "مجرد";
                    model.MilitaryServiceStatus = "خدمت کرده است";
                    model.PersonnelImage = user.PersonnelImage;
                    model.Email = user.Email;
                    model.Username = user.UserName;
                }
                else
                {
                    model.Address = applicantInfo.Address;
                    model.Birthday = new PersianDateTime(applicantInfo.Birth).ToShortDateString();
                    model.BirthLocation = applicantInfo.BirthLocationId;
                    model.FatherName = applicantInfo.Fathername;
                    model.Firstname = user.Firstname;
                    model.Gender = applicantInfo.Gender;
                    model.IdentitySerialNumber = applicantInfo.IdentitySerialNumber;
                    model.Lastname = user.Lastname;
                    model.MaritalStatus = applicantInfo.MaritalStatus;
                    model.MilitaryServiceStatus = applicantInfo.MilitaryServiceStatus;
                    model.NationalCode = applicantInfo.NationalCode;
                    model.Nationality = applicantInfo.Nationality;
                    model.Religion = applicantInfo.Religion;
                    model.TelNumber = applicantInfo.TelNumber;
                    model.CityId = applicantInfo.CityId;
                    model.BirthStateId = applicantInfo.BirthStateId;
                    model.StateId = applicantInfo.StateId;
                    model.PersonnelImage = user.PersonnelImage;
                    model.Username = user.UserName;
                    model.Email = user.Email;
                    model.District = applicantInfo.District;
                    model.Street = applicantInfo.Street;
                    model.Number = applicantInfo.Number;
                    model.ZipCode = applicantInfo.ZipCode;
                }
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

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveFirstStep(CreateApplicantStepOne c, IFormFile avatar)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            bool userInfoHasBeenChanged = false;
            ApplicationUser userInfo = new();

            if (string.IsNullOrEmpty(c.UserId))
            {
                if (await _userManager.Users.AnyAsync(a => a.UserName.Equals(c.Username)))
                {
                    TempData["msg"] = "شماره تلفن همراه ارسالی قبلا در سیستم ثبت شده است. |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                string password = c.Password;
                if (string.IsNullOrWhiteSpace(password))
                    password = "1234@Hanyco";

                var createResult = await _userManager.CreateAsync(new ApplicationUser
                {
                    Firstname = c.Firstname,
                    Lastname = c.Lastname,
                    PhoneNumber = c.Username,
                    UserName = c.Username,
                    RegisterDate = DateTime.Now,
                    Email = c.Email
                }, password);

                if (createResult.Succeeded)
                {
                    userInfo = await _userManager.FindByNameAsync(c.Username);
                    c.UserId = await _userManager.GetUserIdAsync(userInfo);
                }
                else
                {
                    TempData["msg"] = "خطای برقرای ارتباط با سرور جهت ایجاد کاربر جدید. |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }
            }
            else
            {
                userInfo = await _userManager.FindByIdAsync(c.UserId);
            }



            c.NationalCode = c.NationalCode.PersianToEnglish().Replace(" ", "").Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");
            if (await db.ApplicantInfo.AnyAsync(a => a.NationalCode.Equals(c.NationalCode) && !a.UserId.Equals(c.UserId)))
            {
                TempData["msg"] = "کد ملی وارد شده توسط شما، قبلا در سیستم ثبت شده است. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            c.Username = c.Username.PersianToEnglish().Replace(" ", "").Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");
            c.TelNumber = c.TelNumber.PersianToEnglish().Replace(" ", "").Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");
            c.IdentitySerialNumber = c.IdentitySerialNumber.PersianToEnglish().Replace(" ", "").Replace(((char)10).ToString(), "").Replace(((char)13).ToString(), "");

            //birthday validation
            if (!string.IsNullOrWhiteSpace(c.Birthday))
            {
                if (c.Birthday.Length != 10)
                {
                    TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }
            }
            else
            {
                TempData["msg"] = "لطفا تاریخ تولد را ارسال نمائید.|danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            int slashQuantity = 0;
            foreach (var character in c.Birthday)
            {
                if (character == '/')
                    slashQuantity++;
            }

            if (slashQuantity != 2)
            {
                TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var birth = c.Birthday.PersianToEnglish().Split('/');
            int year = Convert.ToInt32(birth[0]);
            int month = Convert.ToInt32(birth[1]);
            int day = Convert.ToInt32(birth[2]);

            if ((year < 1300 || year > 1400) || (month < 1 || month > 12) || (day < 1 || day > 31))
            {
                TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            //birthday validation


            if (await db.ApplicantInfo.AnyAsync(a => a.UserId.Equals(c.UserId)))
            {
                var i = await db.ApplicantInfo.SingleAsync(a => a.UserId.Equals(c.UserId));
                i.Address = c.Address;
                i.Birth = new PersianDateTime(year, month, day).ToDateTime();
                i.BirthLocationId = c.BirthLocation.Value;
                i.Fathername = c.FatherName;
                i.Gender = c.Gender;
                i.IdentitySerialNumber = c.IdentitySerialNumber;
                i.MaritalStatus = c.MaritalStatus;
                i.MilitaryServiceStatus = c.MilitaryServiceStatus;
                i.NationalCode = c.NationalCode;
                i.Nationality = c.Nationality;
                i.Phonenumber = c.Username;
                i.Religion = c.Religion;
                i.TelNumber = c.TelNumber;
                i.LastEdit = DateTime.Now;
                i.CityId = c.CityId.Value;
                i.StateId = c.StateId.Value;
                i.BirthStateId = c.BirthStateId.Value;
                i.District = c.District;
                i.Street = c.Street;
                i.Number = c.Number;
                i.ZipCode = c.ZipCode;

                if (avatar != null)
                {
                    if (!string.IsNullOrEmpty(userInfo.PersonnelImage))
                        Helpers.ImageFileHelper.Delete(_webHostEnvironment.WebRootPath, userInfo.PersonnelImage);

                    userInfo.PersonnelImage = Helpers.ImageFileHelper.Save(_webHostEnvironment.WebRootPath, avatar, c.NationalCode);
                    userInfoHasBeenChanged = true;
                }

                db.Update(i);
            }
            else
            {
                ApplicantInfo applicantInfo = new()
                {
                    Address = c.Address,
                    Birth = new PersianDateTime(year, month, day).ToDateTime(),
                    BirthLocationId = c.BirthLocation.Value,
                    Fathername = c.FatherName,
                    Gender = c.Gender,
                    IdentitySerialNumber = c.IdentitySerialNumber,
                    MaritalStatus = c.MaritalStatus,
                    MilitaryServiceStatus = c.MilitaryServiceStatus,
                    NationalCode = c.NationalCode,
                    Nationality = c.Nationality,
                    Phonenumber = c.Username,
                    Religion = c.Religion,
                    TelNumber = c.TelNumber,
                    IsCompleted = false,
                    CityId = c.CityId.Value,
                    UserId = c.UserId,
                    BirthStateId = c.BirthStateId.Value,
                    StateId = c.StateId.Value,
                    District = c.District,
                    Street = c.Street,
                    Number = c.Number,
                    ZipCode = c.ZipCode,
                    ApplicantStatusId = 1
                };

                if (avatar != null)
                {
                    userInfo.PersonnelImage = Helpers.ImageFileHelper.Save(_webHostEnvironment.WebRootPath, avatar, c.NationalCode);
                    userInfoHasBeenChanged = true;
                }

                db.Add(applicantInfo);
            }

            userInfo.PhoneNumberConfirmed = true;

            if (c.Email != userInfo.Email)
            {
                userInfo.Email = c.Email;
                userInfoHasBeenChanged = true;
            }

            if (userInfo.Firstname != c.Firstname)
            {
                userInfo.Firstname = c.Firstname;
                userInfoHasBeenChanged = true;
            }

            if (userInfo.Lastname != c.Lastname)
            {
                userInfo.Lastname = c.Lastname;
                userInfoHasBeenChanged = true;
            }

            try
            {
                await db.SaveChangesAsync();

                if (userInfoHasBeenChanged)
                    await _userManager.UpdateAsync(userInfo);

                TempData["msg"] = "اطلاعات فردی با موفقیت ذخیره شد. لطفا مراحل بعدی را نیز تکمیل نمائید. |success";
                return RedirectToAction(nameof(FamilyInformation), new { id = c.UserId });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [Route("{controller}/{action}/{userId?}")]
        public async Task<IActionResult> LastStep(string userId)
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(userId));

            if (form == null) return NotFound();

            ViewData["UserId"] = userId;

            return View(new LastStepVM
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
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var form = await db.ApplicantInfo.FindAsync(l.Id);
            if (form == null)
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا دوباره وارد شوید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (l.DrivingLicense.Length == 0)
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا یکی از گزینه های گواهینامه را انتخاب نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            l.RequestedSalary = l.RequestedSalary.PersianToEnglish().Replace(",", "");

            if (!l.RequestedSalary.isNumber())
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. حقوق درج شده باید یک عدد باشد. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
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

            //checking Acquaintance
            if (!await db.Acquaintance.AnyAsync(a => a.ApplicantId.Equals(form.Id)))
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا حداقل یک مورد در قسمت آشنایان درج کنید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            //checking steps
            if (await db.FamilyInformation.AsNoTracking().CountAsync(a => a.FormId.Equals(l.Id)) < 2)
            {
                TempData["msg"] = "حداقل دو مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction(nameof(FamilyInformation), new { id = form.UserId });
            }
            if (!await db.EducationInfo.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
                return RedirectToAction(nameof(EducationInformation), new { id = form.UserId });
            }
            //if (!await db.WorkExperience.AsNoTracking().AnyAsync(a => a.FormId.Equals(l.Id)))
            //{
            //    TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید. |danger";
            //    return RedirectToAction(nameof(WorkExprience), new { id = form.UserId });
            //}

            if (!form.IsCompleted)
            {
                form.IsCompleted = true;

                db.Update(form);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Review), new { userId = form.UserId });
        }

        [HttpGet]
        [Route("{controller}/{action}/{userId}")]
        public async Task<IActionResult> Review(string userId)
        {
            ViewData["UserId"] = userId;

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
                .Where(a => a.UserId.Equals(userId))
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

        #region FamilyInformation
        [HttpGet]
        public async Task<IActionResult> FamilyInformation(string id)
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(id));

            if (form == null) return NotFound();

            ViewData["UserId"] = id;

            return View(await db.FamilyInformation.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Firstname).ThenBy(a => a.Lastname).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateFamilyInformation(string userId)
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(userId)).Id;
            return PartialView("~/Views/Form/Create/FamilyInformation.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateFamilyInformation(FamilyInformation input, string dateString)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (!input.Relationship.Contains("فرزند") && string.IsNullOrWhiteSpace(input.Job))
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا شغل را پر کنید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            //birthday validation
            if (!string.IsNullOrWhiteSpace(dateString))
            {
                if (dateString.Length != 10)
                {
                    TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }
            }
            else
            {
                TempData["msg"] = "لطفا تاریخ تولد را ارسال نمائید.|danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            int slashQuantity = 0;
            foreach (var character in dateString)
            {
                if (character == '/')
                    slashQuantity++;
            }

            if (slashQuantity != 2)
            {
                TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var birth = dateString.PersianToEnglish().Split('/');
            int year = Convert.ToInt32(birth[0]);
            int month = Convert.ToInt32(birth[1]);
            int day = Convert.ToInt32(birth[2]);

            if ((year < 1300 || year > 1400) || (month < 1 || month > 12) || (day < 1 || day > 31))
            {
                TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            //birthday validation

            input.Birth = new PersianDateTime(year, month, day).ToDateTime();

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            input.Education = input.Education.Replace("0", "");

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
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
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (!input.Relationship.Contains("فرزند") && string.IsNullOrWhiteSpace(input.Job))
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا شغل را پر کنید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            //birthday validation
            if (!string.IsNullOrWhiteSpace(dateString))
            {
                if (dateString.Length != 10)
                {
                    TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }
            }
            else
            {
                TempData["msg"] = "لطفا تاریخ تولد را ارسال نمائید.|danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            int slashQuantity = 0;
            foreach (var character in dateString)
            {
                if (character == '/')
                    slashQuantity++;
            }

            if (slashQuantity != 2)
            {
                TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var birth = dateString.PersianToEnglish().Split('/');
            int year = Convert.ToInt32(birth[0]);
            int month = Convert.ToInt32(birth[1]);
            int day = Convert.ToInt32(birth[2]);

            if ((year < 1300 || year > 1400) || (month < 1 || month > 12) || (day < 1 || day > 31))
            {
                TempData["msg"] = "تاریخ تولد وارد شده معتبر نمی باشد. تاریخ معتبر: yyyy/mm/dd |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            //birthday validation

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            input.Birth = new PersianDateTime(year, month, day).ToDateTime();

            var item = await db.FamilyInformation.FindAsync(input.Id);
            item.Education = input.Education.Replace("0", "");
            item.Firstname = input.Firstname;
            item.Job = input.Job;
            item.Lastname = input.Lastname;
            item.Relationship = input.Relationship;
            item.Birth = input.Birth;

            db.Update(item);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFamilyInformation(int id)
        {
            var item = await db.FamilyInformation.SingleOrDefaultAsync(a => a.Id.Equals(id));
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(item.FormId));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region EducationInformation
        public async Task<IActionResult> EducationInformation(string id)
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(id));

            if (form == null) return NotFound();

            if (await db.FamilyInformation.AsNoTracking().CountAsync(a => a.FormId.Equals(form.Id)) < 2)
            {
                TempData["msg"] = "حداقل دو مورد در این قسمت باید درج کنید سپس به مرحله بعدی بروید. |danger";
                return RedirectToAction(nameof(FamilyInformation), new { id = id });
            }

            ViewData["UserId"] = id;

            return View(await db.EducationInfo.Where(a => a.FormId.Equals(form.Id)).Include(a => a.AcademicOrientation).Include(a => a.FieldOfStudy).OrderBy(a => a.Date).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> CreateEducationInformation(string userId)
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(userId)).Id;

            var fields = await db.FieldOfStudy.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
            ViewData["AcademicOrientations"] = await db.AcademicOrientation.AsNoTracking().Where(a => a.FieldOfStudyId.Equals(fields.First().Id)).OrderBy(a => a.Name).ToListAsync();
            ViewData["FieldOfStudies"] = fields;
            return PartialView("~/Views/Form/Create/EducationInformation.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateEducationInformation(EducationInfo input, string dateString)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            if (input.EducationLevel == "سیکل")
            {
                input.AcademicOrientationId = 2713;
                input.FieldOfStudyId = 76;
            }
            else if (input.EducationLevel == "دیپلم")
            {
                input.AcademicOrientationId = 2713;
                input.FieldOfStudyId = 77;
            }

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
            if (applicantInfo == null)
                return NotFound();

            if (dateString == null)
            {
                TempData["msg"] = "تاریخ اخذ مدرک تحصیلی را وارد نمایید |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var date = dateString.PersianToEnglish().Split('/');
            input.Date = new PersianDateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2])).ToDateTime();

            if (applicantInfo.Birth.Year >= input.Date.Year)
            {
                TempData["msg"] = "سال اخذ مدرک تحصیلی باید از سال تولد بیشتر باشد |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception ex)
            {
                TempData["msg"] = $"{ex.Message}. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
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
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
            if (applicantInfo == null)
                return NotFound();

            var date = dateString.PersianToEnglish().Split('/');
            input.Date = new PersianDateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2])).ToDateTime();

            if (applicantInfo.Birth.Year >= input.Date.Year)
            {
                TempData["msg"] = "سال اخذ مدرک تحصیلی باید از سال تولد بیشتر باشد |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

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
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEducationInformation(int id)
        {
            var item = await db.EducationInfo.SingleOrDefaultAsync(a => a.Id.Equals(id));
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(item.FormId));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region WorkExprience
        public async Task<IActionResult> WorkExprience(string id)
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(id));

            if (form == null) return NotFound();

            if (!await db.EducationInfo.AnyAsync(a => a.FormId.Equals(form.Id)))
            {
                TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید سپس به مرحله بعدی بروید. |danger";
                return RedirectToAction(nameof(EducationInformation), new { id = id });
            }

            ViewData["UserId"] = id;


            return View(await db.WorkExperience.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateWorkExprience(string userId)
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(userId)).Id;
            return PartialView("~/Views/Form/Create/WorkExprience.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkExprience(WorkExperienceVM input)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }


            input.Salary = input.Salary.PersianToEnglish().Replace(",", "");

            if (!input.Salary.isNumber())
            {
                TempData["msg"] = "حقوق درج شده باید یک عدد باشد. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }


            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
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
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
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
                FormId = a.ApplicantInfo.Id,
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
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }


            input.Salary = input.Salary.PersianToEnglish().Replace(",", "");

            if (!input.Salary.isNumber())
            {
                TempData["msg"] = "حقوق درج شده باید یک عدد باشد. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }


            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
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
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteWorkExprience(int id)
        {
            var item = await db.WorkExperience.SingleOrDefaultAsync(a => a.Id.Equals(id));
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(item.FormId));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region LanguageSkill
        public async Task<IActionResult> LanguageSkill(string id)
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(id));

            if (form == null) return NotFound();

            //if (!await db.WorkExperience.AnyAsync(a => a.FormId.Equals(form.Id)))
            //{
            //    TempData["msg"] = "حداقل یک مورد در این قسمت باید درج کنید سپس به مرحله بعدی بروید. |danger";
            //    return RedirectToAction(nameof(WorkExprience), new { id = id });
            //}

            ViewData["UserId"] = id;

            return View(await db.LanguageSkill.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateLanguageSkill(string userId)
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(userId)).Id;
            return PartialView("~/Views/Form/Create/LanguageSkill.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateLanguageSkill(LanguageSkill input)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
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
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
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
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLanguageSkill(int id)
        {
            var item = await db.LanguageSkill.SingleOrDefaultAsync(a => a.Id.Equals(id));
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(item.FormId));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Skills
        public async Task<IActionResult> Skills(string id)
        {
            var form = await db.ApplicantInfo.AsNoTracking().SingleOrDefaultAsync(a => a.UserId.Equals(id));

            if (form == null) return NotFound();

            ViewData["UserId"] = id;

            return View(await db.Skills.AsNoTracking().Where(a => a.FormId.Equals(form.Id)).OrderBy(a => a.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateSkill(string userId)
        {
            ViewBag.FormId = db.ApplicantInfo.AsNoTracking().Single(a => a.UserId.Equals(userId)).Id;
            return PartialView("~/Views/Form/Create/Skill.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateSkill(Skills input)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
            if (applicantInfo == null)
                return NotFound();

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);

            db.Add(input);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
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
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.FormId));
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
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            var item = await db.Skills.SingleOrDefaultAsync(a => a.Id.Equals(id));
            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(item.FormId));

            if (item == null) return NotFound();
            db.Remove(item);

            applicantInfo.LastEdit = DateTime.Now;
            db.Update(applicantInfo);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region ApplicantAcquaintance
        [HttpGet]
        public IActionResult CreateApplicantAcquaintance(int applicantId)
        {
            ViewBag.FormId = applicantId;
            return PartialView("~/Views/Form/Create/ApplicantAcquaintance.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplicantAcquaintance(CreateApplicantAcquaintanceVM input)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.ApplicantId));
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
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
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

            var applicantInfo = await db.ApplicantInfo.SingleOrDefaultAsync(a => a.Id.Equals(input.ApplicantId));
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
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteApplicantAcquaintance(int id)
        {
            var item = await db.Acquaintance.SingleOrDefaultAsync(a => a.Id.Equals(id));

            if (item == null) return NotFound();
            db.Remove(item);
            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region ApplicantStatus
        [HttpGet]
        public async Task<IActionResult> ApplicantStatus()
        {
            return View(await db.ApplicantStatus.AsNoTracking().Where(a => !a.IsSystemic && !a.IsDisabled).OrderByDescending(a => a.Id).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplicantStatus(ApplicantStatus input)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            input.IsSystemic = false;
            input.IsDisabled = false;
            db.Add(input);

            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            }
            catch (Exception)
            {
                throw;
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> EditApplicantStatus(int id)
        {
            return PartialView("~/Views/Admin/Edit/ApplicantStatus.cshtml", await db.ApplicantStatus.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditApplicantStatus(ApplicantStatus input)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "اطلاعات فرم ناقص است. لطفا بررسی و دوباره ارسال نمائید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var item = await db.ApplicantStatus.FindAsync(input.Id);
            item.Title = input.Title;

            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            }
            catch (Exception)
            {
                throw;
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> DeleteApplicantStatus(int id)
        {
            var item = await db.ApplicantStatus.Include(a => a.Applicants).FirstOrDefaultAsync(a => a.Id.Equals(id));

            if (item.Applicants.Any())
                item.IsDisabled = true;
            else
                db.Remove(item);


            try
            {
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            }
            catch (Exception)
            {
                throw;
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion
    }
}
