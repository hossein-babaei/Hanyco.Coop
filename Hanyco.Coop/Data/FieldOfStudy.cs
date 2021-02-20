using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hanyco.Coop.Data
{
    public class FieldOfStudy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public ICollection<EducationInfo> EducationInfos { get; set; }
        public ICollection<AcademicOrientation> AcademicOrientations { get; set; }
    }
}
