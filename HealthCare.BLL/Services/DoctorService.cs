namespace HealthCare.BLL.Services
{
    public sealed class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<PaginatedList<Doctor>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize)
        {
            var query = _unitOfWork.Doctors.Search(searchValue);
            var page = await PaginatedList<Doctor>.CreateAsync(query, pageIndex, pageSize);
            return Result<PaginatedList<Doctor>>.Success(page);
        }

        public async Task<Result<Doctor>> GetByIdAsync(int id)
        {
            var doctor = await _unitOfWork.Doctors.GetAsync(id);
            return doctor is null
                ? Result<Doctor>.Failure("Doctor is not found.")
                : Result<Doctor>.Success(doctor);
        }

        public async Task<Result<Doctor>> CreateAsync(Doctor doctor)
        {
            await _unitOfWork.Doctors.CreateAsync(doctor);
            await _unitOfWork.SaveChangesAsync();
            return Result<Doctor>.Success(doctor);
        }

        public async Task<Result<Doctor>> UpdateAsync(Doctor doctor)
        {
            var existing = await _unitOfWork.Doctors.GetAsync(doctor.Id);
            if (existing is null)
                return Result<Doctor>.Failure("Doctor is not found.");

            existing.Name = doctor.Name;
            existing.Specialization = doctor.Specialization;
            existing.ImageName = doctor.ImageName;

            _unitOfWork.Doctors.Update(existing);
            await _unitOfWork.SaveChangesAsync();
            return Result<Doctor>.Success(existing);
        }

        public async Task<Result<Doctor>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);
            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Doctors.Delete(result.Data);   // soft delete (SoftDeleteInterceptor)
            await _unitOfWork.SaveChangesAsync();
            return result;
        }
    }
}
