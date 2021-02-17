using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hanyco.Coop.Data
{
    public class State
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(64)]
        public string Name { get; set; }

        public ICollection<City> Cities { get; set; }
    }
}
