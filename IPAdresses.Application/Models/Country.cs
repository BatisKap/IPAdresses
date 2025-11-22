using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace IPAdresses.Application.Models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "char(2)")]
        public string TwoLetterCode { get; set; }

        [Required]
        [Column(TypeName = "char(3)")]
        public string ThreeLetterCode { get; set; }

        [Required]
        [Column(TypeName = "datetime2(7)")]
        public DateTime CreatedAt { get; set; }

        public ICollection<IPAddress> IPAddresses { get; set; }
    }
}
