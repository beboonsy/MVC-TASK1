using AutoMapper;

namespace HealthCare.PL.Helper
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorViewModel>()
                .ForMember(d => d.AppointmentsCount, o => o.MapFrom(s => s.Appointments.Count))
                .ForMember(d => d.Image, o => o.Ignore());

            CreateMap<DoctorViewModel, Doctor>()
                .ForMember(d => d.Appointments, o => o.Ignore());
        }
    }
}
