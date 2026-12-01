namespace HealthCare.DAL.Models
{
    public class Appointment : BaseEntity
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }

        // Every Appointment belongs to one Patient and one Doctor.
        public Patient? Patient { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
