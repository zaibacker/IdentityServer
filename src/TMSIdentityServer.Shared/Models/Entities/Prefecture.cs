using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TMSIdentityServer.Shared.Models.Entities
{
    [Table("PostalMailPrefecture")]
    public class Prefecture
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PrefectureCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string PrefectureName { get; set; }

        //Relationships
        public ICollection<City> Cities { get; set; }
    }
}