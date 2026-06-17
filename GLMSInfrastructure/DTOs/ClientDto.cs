using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLMSInfrastructure.DTOs
{
    public class ClientDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string ContactDetails { get; set; }

        [Required]
        [StringLength(50)]
        public string Region { get; set; }
    }
}