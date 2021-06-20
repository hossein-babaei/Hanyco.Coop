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
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string Firstname { get; set; }

        [Display(Name = "فامیلی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string Lastname { get; set; }

        [Display(Name = "نسبت")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Relationship { get; set; }

        [Display(Name = "تحصیلات")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Education { get; set; }

        [Display(Name = "شغل")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public string Job { get; set; }

        [Display(Name = "تاریخ تولد")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public DateTime Birth { get; set; }

        //[Display(Name = "جنسیت")]
        //[Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        //[StringLength(5)]
        //public string Gender { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantInfo))]
        public int FormId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
