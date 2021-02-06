using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hanyco.Coop.Data
{
    public class Skills
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "عنوان مهارت")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string SkillName { get; set; }

        [Display(Name = "میزان تبحر")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string SkillLevel { get; set; }

        [Display(Name = "محل یادگیری")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string StudyLocation { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantInfo))]
        public int FormId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
