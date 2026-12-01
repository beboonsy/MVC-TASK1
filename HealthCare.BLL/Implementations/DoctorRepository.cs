namespace HealthCare.BLL.Implementations
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<Doctor> Search(string? searchValue)
        {
            var query = _dbSet.AsNoTracking().Include(d => d.Appointments).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                var term = searchValue.Trim();
                query = query.Where(d => d.Name.Contains(term) || d.Specialization.Contains(term));
            }

            return query.OrderBy(d => d.Id);
        }
    }
}
