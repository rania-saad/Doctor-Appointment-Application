using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Domain.Models
{
    public class PrivacyPolicy : AuditableEntity
    {
        [Required]
        [Column("content", TypeName = "text")]
        public string Content { get; set; }

        [Required]
        [StringLength(50)]
        [Column("version")]
        public string Version { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Required]
        [Column("effective_date")]
        public DateTime EffectiveDate { get; set; }
    }
}
