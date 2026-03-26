using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Domain.Models
{
    public class Faq : AuditableEntity
    {
        [Required]
        [StringLength(500)]
        [Column("question")]
        public string Question { get; set; }

        [Required]
        [Column("answer", TypeName = "text")]
        public string Answer { get; set; }

        [Column("order")]
        public int Order { get; set; } = 0;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }

}
