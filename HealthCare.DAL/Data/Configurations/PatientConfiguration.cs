using HealthCare.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.DAL.Data.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(p => p.Name);
            builder.HasMany(p => p.Appointments).WithOne(a => a.Patient)
                   .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
