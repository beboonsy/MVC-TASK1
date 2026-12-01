using System.ComponentModel.DataAnnotations;

namespace HealthCare.DAL.Models
{
    public class Doctor : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        public string? ImageName { get; set; }

        // One Doctor can have many Appointments.
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
