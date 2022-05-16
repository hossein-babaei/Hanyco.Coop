using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hanyco.Coop.Data
{
    public class ApplicantStatus
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(32, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Title { get; set; }
        public bool IsSystemic { get; set; }
        public bool IsDisabled { get; set; }

        public ICollection<ApplicantInfo> Applicants { get; set; }
    }
}
