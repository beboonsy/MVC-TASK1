using HealthCare.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.DAL.Data.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.ToTable("Doctors");
            builder.Property(d => d.Name).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Specialization).IsRequired().HasMaxLength(100);
            builder.HasIndex(d => d.Specialization);
            builder.HasMany(d => d.Appointments).WithOne(a => a.Doctor)
                   .HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
