using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hanyco.Coop.Data
{
    public class ApplicantAcquaintances
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(128)]
        public string FullName { get; set; }

        [Required]
        [StringLength(128)]
        public string Type { get; set; }

        [Required]
        [StringLength(128)]
        public string Duration { get; set; }

        [Required]
        [StringLength(512)]
        public string AddressOrTel { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantInfo))]
        public int ApplicantId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }
}
