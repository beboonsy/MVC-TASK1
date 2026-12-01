using System.ComponentModel.DataAnnotations;

namespace HealthCare.PL.ViewModels
{
    public class DoctorViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required.")]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
        public string? ImageName { get; set; }

        [Display(Name = "Appointments")]
        public int AppointmentsCount { get; set; }
    }
}
