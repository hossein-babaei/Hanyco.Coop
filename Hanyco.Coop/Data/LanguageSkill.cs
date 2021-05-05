using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hanyco.Coop.Data
{
    public class LanguageSkill
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "نام زبان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string LanguageName { get; set; }

        [Display(Name = "تبحر در خواندن")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string ReadingSkill { get; set; }

        [Display(Name = "تبحر در نوشتن")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string WritingSkill { get; set; }

        [Display(Name = "تبحر در مکالمه")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string SpeakingSkill { get; set; }

        [Display(Name = "محل/نوع یادگیری")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string StudyLocation { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantInfo))]
        public int FormId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
