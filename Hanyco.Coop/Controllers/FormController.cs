using Hanyco.Coop.Data;
using Hanyco.Coop.Models;
using Helpers;
using MD.PersianDateTime.Standard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Hanyco.Coop.Controllers
{
    [Authorize]
    public class FormController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;

        public FormController(ApplicationDbContext db, IEmailSender emailSender, UserManager<ApplicationUser> userManager)
        {
            this.db = db;
            _emailSender = emailSender;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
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

            if (Request.IsAjaxRequest())
                return PartialView("_FirstStep", model);
            else
                return View(model);
        }
    }
}
