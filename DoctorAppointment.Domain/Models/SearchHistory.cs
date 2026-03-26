using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DoctorAppointment.Domain.Models
{
    public class SearchHistory : AuditableEntity
    {
        [Required]
        [Column("patient_id")]
        public string PatientId { get; set; }

        [Required]
        [StringLength(255)]
        [Column("search_query")]
        public string SearchQuery { get; set; }

        [Required]
        [Column("search_type")]
        public SearchType SearchType { get; set; }

        [Column("search_latitude")]
        public double? SearchLatitude { get; set; }

        [Column("search_longitude")]
        public double? SearchLongitude { get; set; }

        // Navigation Property
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }
    }
}
