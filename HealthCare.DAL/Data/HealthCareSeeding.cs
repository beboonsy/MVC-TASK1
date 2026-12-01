using HealthCare.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.DAL.Data
{
    public static class HealthCareSeeding
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (await context.Patients.AnyAsync() || await context.Doctors.AnyAsync())
                return;

            var ahmed = new Patient { Name = "Ahmed Hassan", DateOfBirth = new DateTime(1995, 4, 12) };
            var mona = new Patient { Name = "Mona Ali", DateOfBirth = new DateTime(2000, 8, 21) };
            var omar = new Patient { Name = "Omar Samir", DateOfBirth = new DateTime(1988, 1, 15) };

            var sara = new Doctor { Name = "Dr. Sara Mohamed", Specialization = "Cardiology" };
            var karim = new Doctor { Name = "Dr. Karim Adel", Specialization = "Pediatrics" };
            var nada = new Doctor { Name = "Dr. Nada Mostafa", Specialization = "Dermatology" };

            var start = DateTime.Today.AddDays(1);

            await context.Patients.AddRangeAsync(ahmed, mona, omar);
            await context.Doctors.AddRangeAsync(sara, karim, nada);
            await context.Appointments.AddRangeAsync(
                new Appointment { Patient = ahmed, Doctor = sara, AppointmentDate = start.AddHours(10) },
                new Appointment { Patient = mona, Doctor = karim, AppointmentDate = start.AddDays(1).AddHours(12).AddMinutes(30) },
                new Appointment { Patient = omar, Doctor = nada, AppointmentDate = start.AddDays(2).AddHours(9) });

            await context.SaveChangesAsync();
        }
    }
}
