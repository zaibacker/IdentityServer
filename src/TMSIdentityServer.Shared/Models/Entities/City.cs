using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TMSIdentityServer.Shared.Models.Entities
{
    [Table("PostalMailCity")]
    public class City
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CityCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string CityName { get; set; }

        //Relationships
        public Prefecture Prefecture { get; set; }

        public ICollection<Town> Towns { get; set; }
    }
}