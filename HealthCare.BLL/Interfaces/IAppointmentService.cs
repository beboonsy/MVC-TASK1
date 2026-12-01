namespace HealthCare.BLL.Interfaces
{
    public interface IAppointmentService
    {
        Task<Result<PaginatedList<Appointment>>> GetAllAsync(string? searchValue, DateTime? dateFrom, DateTime? dateTo, int pageIndex, int pageSize);
        Task<Result<Appointment>> GetByIdAsync(int id);
        Task<Result<Appointment>> CreateAsync(Appointment appointment);
        Task<Result<Appointment>> UpdateAsync(Appointment appointment);
        Task<Result<Appointment>> DeleteAsync(int id);
    }
}
