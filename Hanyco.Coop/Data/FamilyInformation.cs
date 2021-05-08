using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hanyco.Coop.Data
{
    public class FamilyInformation
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "نام")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Firstname { get; set; }

        [Display(Name = "فامیلی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Lastname { get; set; }

        [Display(Name = "نسبت")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Relationship { get; set; }

        [Display(Name = "تحصیلات")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Education { get; set; }

        [Display(Name = "شغل")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Job { get; set; }

        [Display(Name = "تاریخ تولد")]
        public DateTime Birth { get; set; }

        [Display(Name = "جنسیت")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(5)]
        public string Gender { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantInfo))]
        public int FormId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
