using AutoMapper;

namespace HealthCare.PL.Helper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, AppointmentViewModel>()
                .ForMember(d => d.PatientName, o => o.MapFrom(s => s.Patient == null ? null : s.Patient.Name))
                .ForMember(d => d.DoctorName, o => o.MapFrom(s => s.Doctor == null ? null : s.Doctor.Name))
                .ForMember(d => d.DoctorSpecialization, o => o.MapFrom(s => s.Doctor == null ? null : s.Doctor.Specialization));

            CreateMap<AppointmentViewModel, Appointment>()
                .ForMember(d => d.Patient, o => o.Ignore())
                .ForMember(d => d.Doctor, o => o.Ignore());
        }
    }
}
