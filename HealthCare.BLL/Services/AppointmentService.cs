namespace HealthCare.BLL.Services
{
    public sealed class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<PaginatedList<Appointment>>> GetAllAsync(
            string? searchValue, DateTime? dateFrom, DateTime? dateTo, int pageIndex, int pageSize)
        {
            var query = _unitOfWork.Appointments.Search(searchValue, dateFrom, dateTo);
            var page = await PaginatedList<Appointment>.CreateAsync(query, pageIndex, pageSize);
            return Result<PaginatedList<Appointment>>.Success(page);
        }

        public async Task<Result<Appointment>> GetByIdAsync(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetWithDetailsAsync(id);
            return appointment is null
                ? Result<Appointment>.Failure("Appointment is not found.")
                : Result<Appointment>.Success(appointment);
        }

        public async Task<Result<Appointment>> CreateAsync(Appointment appointment)
        {
            var error = await ValidateAsync(appointment, excludeAppointmentId: 0);
            if (error is not null)
                return Result<Appointment>.Failure(error);

            await _unitOfWork.Appointments.CreateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();
            return Result<Appointment>.Success(appointment);
        }

        public async Task<Result<Appointment>> UpdateAsync(Appointment appointment)
        {
            var existing = await _unitOfWork.Appointments.GetAsync(appointment.Id);
            if (existing is null)
                return Result<Appointment>.Failure("Appointment is not found.");

            var error = await ValidateAsync(appointment, excludeAppointmentId: appointment.Id);
            if (error is not null)
                return Result<Appointment>.Failure(error);

            existing.PatientId = appointment.PatientId;
            existing.DoctorId = appointment.DoctorId;
            existing.AppointmentDate = appointment.AppointmentDate;

            _unitOfWork.Appointments.Update(existing);
            await _unitOfWork.SaveChangesAsync();
            return Result<Appointment>.Success(existing);
        }

        public async Task<Result<Appointment>> DeleteAsync(int id)
        {
            var existing = await _unitOfWork.Appointments.GetAsync(id);
            if (existing is null)
                return Result<Appointment>.Failure("Appointment is not found.");

            _unitOfWork.Appointments.Delete(existing);   // soft delete
            await _unitOfWork.SaveChangesAsync();
            return Result<Appointment>.Success(existing);
        }

        // Business rules: the patient and the doctor must exist, and a doctor
        // cannot have two appointments at the same date and time.
        private async Task<string?> ValidateAsync(Appointment appointment, int excludeAppointmentId)
        {
            if (await _unitOfWork.Patients.GetAsync(appointment.PatientId) is null)
                return "Patient was not found.";

            if (await _unitOfWork.Doctors.GetAsync(appointment.DoctorId) is null)
                return "Doctor was not found.";

            if (await _unitOfWork.Appointments.IsDoctorBusyAsync(
                    appointment.DoctorId, appointment.AppointmentDate, excludeAppointmentId))
                return "The doctor already has an appointment at this date and time.";

            return null;
        }
    }
}
