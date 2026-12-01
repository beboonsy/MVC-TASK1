namespace HealthCare.BLL.Services
{
    public sealed class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<PaginatedList<Patient>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize)
        {
            var query = _unitOfWork.Patients.Search(searchValue);
            var page = await PaginatedList<Patient>.CreateAsync(query, pageIndex, pageSize);
            return Result<PaginatedList<Patient>>.Success(page);
        }

        public async Task<Result<Patient>> GetByIdAsync(int id)
        {
            var patient = await _unitOfWork.Patients.GetAsync(id);
            return patient is null
                ? Result<Patient>.Failure("Patient is not found.")
                : Result<Patient>.Success(patient);
        }

        public async Task<Result<Patient>> CreateAsync(Patient patient)
        {
            // Business rule: a patient cannot be born in the future.
            if (patient.DateOfBirth.Date > DateTime.UtcNow.Date)
                return Result<Patient>.Failure("Date of birth cannot be in the future.");

            await _unitOfWork.Patients.CreateAsync(patient);
            await _unitOfWork.SaveChangesAsync();
            return Result<Patient>.Success(patient);
        }

        public async Task<Result<Patient>> UpdateAsync(Patient patient)
        {
            if (patient.DateOfBirth.Date > DateTime.UtcNow.Date)
                return Result<Patient>.Failure("Date of birth cannot be in the future.");

            var existing = await _unitOfWork.Patients.GetAsync(patient.Id);
            if (existing is null)
                return Result<Patient>.Failure("Patient is not found.");

            existing.Name = patient.Name;
            existing.DateOfBirth = patient.DateOfBirth;

            _unitOfWork.Patients.Update(existing);
            await _unitOfWork.SaveChangesAsync();
            return Result<Patient>.Success(existing);
        }

        public async Task<Result<Patient>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);
            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Patients.Delete(result.Data);   // soft delete
            await _unitOfWork.SaveChangesAsync();
            return result;
        }
    }
}
