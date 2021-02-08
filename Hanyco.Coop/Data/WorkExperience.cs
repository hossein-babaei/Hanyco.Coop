using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hanyco.Coop.Data
{
    public class WorkExperience
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "نام سازمان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string CompanyName { get; set; }

        [Display(Name = "آخرین پست سازمانی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string OrganizationalPosition { get; set; }

        [Display(Name = "آخرین حقوق دریافتی (ریال)")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Salary { get; set; }

        [Display(Name = "مدت اشتغال به ماه")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public int DurationOfEmployment { get; set; }

        [Display(Name = "دلایل قطع همکاری")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string TerminationReasons { get; set; }

        [Display(Name = "شماره تماس سازمان")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Tel { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantInfo))]
        public int FormId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
