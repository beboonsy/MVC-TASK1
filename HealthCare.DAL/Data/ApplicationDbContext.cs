using HealthCare.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace HealthCare.DAL.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Soft delete: deleted rows are hidden from every query.
            builder.Entity<Patient>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Doctor>().HasQueryFilter(x => !x.IsDeleted);
            // An appointment is also hidden when its Patient or Doctor was soft-deleted.
            builder.Entity<Appointment>().HasQueryFilter(x =>
                !x.IsDeleted && !x.Patient!.IsDeleted && !x.Doctor!.IsDeleted);
        }
    }
}
