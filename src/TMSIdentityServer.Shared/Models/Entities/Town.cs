using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TMSIdentityServer.Shared.Models.Entities
{
    [Table("PostalMailTown")]
    public class Town
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string PostalCode { get; set; }

        [Required]
        [MaxLength(250)]
        public string TownName { get; set; }

        public string Note { get; set; }

        //Relationships
        public City City { get; set; }
    }
}