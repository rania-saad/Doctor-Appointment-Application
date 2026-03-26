using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Domain.Models
{
    public abstract class SoftDeletableEntity : AuditableEntity
    {
        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [NotMapped]
        public bool IsDeleted => DeletedAt.HasValue;
    }
}
