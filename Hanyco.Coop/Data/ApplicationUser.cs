using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace Hanyco.Coop.Data
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [StringLength(128, MinimumLength = 2)]
        public string Firstname { get; set; }

        [PersonalData]
        [StringLength(128, MinimumLength = 2)]
        public string Lastname { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public DateTime? ConfirmationDate { get; set; }

        public bool IsBlocked { get; set; } = false;

        public string BlockReason { get; set; }

        public string PersonnelImage { get; set; }

        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
