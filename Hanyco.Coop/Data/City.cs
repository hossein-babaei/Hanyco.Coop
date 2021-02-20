using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hanyco.Coop.Data
{
    public class City
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(128)]
        public string Name { get; set; }

        public int HRId { get; set; }

        public int? StateId { get; set; }
        public State State { get; set; }

        public ICollection<ApplicantInfo> ApplicantInfos { get; set; }
    }
}
