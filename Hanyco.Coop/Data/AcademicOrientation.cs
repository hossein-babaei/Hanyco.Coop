using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hanyco.Coop.Data
{
    public class AcademicOrientation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public int HRId { get; set; }

        public int? FieldOfStudyId { get; set; }
        public FieldOfStudy FieldOfStudy { get; set; }

        public ICollection<EducationInfo> EducationInfos { get; set; }
    }
}
