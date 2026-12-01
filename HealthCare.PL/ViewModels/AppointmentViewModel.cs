using System.ComponentModel.DataAnnotations;

namespace HealthCare.PL.ViewModels
{
    public class AppointmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a patient.")]
        [Display(Name = "Patient")]
        public int? PatientId { get; set; }

        [Required(ErrorMessage = "Please select a doctor.")]
        [Display(Name = "Doctor")]
        public int? DoctorId { get; set; }

        [Required]
        [Display(Name = "Date & Time")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime AppointmentDate { get; set; }

        // Display-only values (nullable so they are not required when the form is posted).
        [Display(Name = "Patient")]
        public string? PatientName { get; set; }

        [Display(Name = "Doctor")]
        public string? DoctorName { get; set; }

        [Display(Name = "Specialization")]
        public string? DoctorSpecialization { get; set; }
    }
}
