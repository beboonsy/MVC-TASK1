namespace HealthCare.BLL.Implementations
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<Patient> Search(string? searchValue)
        {
            var query = _dbSet.AsNoTracking().Include(p => p.Appointments).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                var term = searchValue.Trim();
                query = query.Where(p => p.Name.Contains(term));
            }

            return query.OrderBy(p => p.Id);
        }
    }
}
