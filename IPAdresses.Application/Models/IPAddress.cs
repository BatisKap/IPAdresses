using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace IPAdresses.Application.Models
{
    public class IPAddress
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        [StringLength(15)]
        public string IP { get; set; }

        [Required]
        [Column(TypeName = "datetime2(7)")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Column(TypeName = "datetime2(7)")]
        public DateTime UpdatedAt { get; set; }

        public Country Country { get; set; }
    }
}
