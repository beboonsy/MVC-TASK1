namespace HealthCare.BLL.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        // Doctors (with their appointments) whose name or specialization contains the search value.
        IQueryable<Doctor> Search(string? searchValue);
    }
}
