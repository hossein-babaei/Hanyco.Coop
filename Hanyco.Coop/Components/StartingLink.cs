using Hanyco.Coop.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Hanyco.Coop.Components
{
    public class StartingLink : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StartingLink(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            bool redirectToReview = false;

            var userForm = await _context.ApplicantInfo.AsNoTracking()
                .SingleOrDefaultAsync(a => a.UserId.Equals(_userManager.GetUserId(UserClaimsPrincipal)));

            if (userForm != null && userForm.IsCompleted)
                redirectToReview = true;

            ViewBag.redirectToReview = redirectToReview;

            return View("StartingLink");
        }
    }
}
