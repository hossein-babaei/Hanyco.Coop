using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hanyco.Coop.Data
{
    public class EducationInfo
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "مقطع تحصیلی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string EducationLevel { get; set; }

        [Display(Name = "رشته تحصیلی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public int FieldOfStudyId { get; set; }
        public FieldOfStudy FieldOfStudy { get; set; }

        [Display(Name = "گرایش تحصیلی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public int AcademicOrientationId { get; set; }
        public AcademicOrientation AcademicOrientation { get; set; }

        [Display(Name = "محل تحصیل")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string Location { get; set; }

        [Display(Name = "تاریخ اخذ مدرک")]
        public DateTime Date { get; set; }

        [Display(Name = "معدل")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [Range(0,20,ErrorMessage ="معدل می بایست بین صفر تا بیست باشد")]
        public double AverageScore { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantInfo))]
        public int FormId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
