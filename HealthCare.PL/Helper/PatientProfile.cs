using AutoMapper;

namespace HealthCare.PL.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientViewModel>()
                .ForMember(d => d.AppointmentsCount, o => o.MapFrom(s => s.Appointments.Count));

            CreateMap<PatientViewModel, Patient>()
                .ForMember(d => d.Appointments, o => o.Ignore());
        }
    }
}
