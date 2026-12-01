using System.ComponentModel.DataAnnotations;

namespace HealthCare.DAL.Models
{
    public class Patient : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        // One Patient can have many Appointments.
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
