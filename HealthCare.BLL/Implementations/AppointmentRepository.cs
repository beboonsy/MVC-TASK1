namespace HealthCare.BLL.Implementations
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<Appointment> Search(string? searchValue, DateTime? dateFrom, DateTime? dateTo)
        {
            var query = _dbSet.AsNoTracking()
                              .Include(a => a.Patient)
                              .Include(a => a.Doctor)
                              .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                var term = searchValue.Trim();
                query = query.Where(a => a.Patient!.Name.Contains(term) || a.Doctor!.Name.Contains(term));
            }

            if (dateFrom.HasValue)
                query = query.Where(a => a.AppointmentDate >= dateFrom.Value);

            if (dateTo.HasValue)
            {
                // A date without a time (00:00) means "until the end of that day".
                var to = dateTo.Value;
                var nextDay = to.AddDays(1);
                query = to.TimeOfDay == TimeSpan.Zero
                    ? query.Where(a => a.AppointmentDate < nextDay)
                    : query.Where(a => a.AppointmentDate <= to);
            }

            return query.OrderBy(a => a.AppointmentDate);
        }

        public async Task<Appointment?> GetWithDetailsAsync(int id)
            => await _dbSet.AsNoTracking()
                           .Include(a => a.Patient)
                           .Include(a => a.Doctor)
                           .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<bool> IsDoctorBusyAsync(int doctorId, DateTime appointmentDate, int excludeAppointmentId = 0)
            => await _dbSet.AnyAsync(a => a.DoctorId == doctorId
                                          && a.AppointmentDate == appointmentDate
                                          && a.Id != excludeAppointmentId);
    }
}
