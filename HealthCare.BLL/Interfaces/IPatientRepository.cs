namespace HealthCare.BLL.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        IQueryable<Patient> Search(string? searchValue);
    }
}
