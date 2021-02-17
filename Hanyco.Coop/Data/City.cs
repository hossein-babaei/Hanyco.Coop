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

        [Required]
        [StringLength(64)]
        public string StateName { get; set; }

        public int HRId { get; set; }

        public int? StateId { get; set; }
        public State State { get; set; }
    }
}
