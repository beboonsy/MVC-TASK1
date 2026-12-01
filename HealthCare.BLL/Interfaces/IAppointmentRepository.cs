namespace HealthCare.BLL.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        IQueryable<Appointment> Search(string? searchValue, DateTime? dateFrom, DateTime? dateTo);
        Task<Appointment?> GetWithDetailsAsync(int id);
        Task<bool> IsDoctorBusyAsync(int doctorId, DateTime appointmentDate, int excludeAppointmentId = 0);
    }
}
