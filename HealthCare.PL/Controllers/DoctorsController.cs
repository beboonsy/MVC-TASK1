using AutoMapper;
using HealthCare.PL.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.PL.Controllers
{   //https://localhost:7058/Doctors   => https://localhost:7058/Doctors/Index
    public class DoctorsController : Controller
    {
        private const int PageSize = 10;
        private const string ImagesFolder = "Images";
        private readonly IDoctorService _doctorService;
        private readonly IMapper _mapper;

        public DoctorsController(IDoctorService doctorService, IMapper mapper)
        {
            _doctorService = doctorService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
        {
            var result = await _doctorService.GetAllAsync(searchValue, pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            var doctors = _mapper.Map<IEnumerable<DoctorViewModel>>(result.Data);
            var model = PaginatedList<DoctorViewModel>.Create(doctors, result.Data.TotalCount, result.Data.PageIndex, PageSize);

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
            => View(new DoctorViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorViewModel doctorVM)
        {
            ValidateImage(doctorVM);

            if (!ModelState.IsValid)
                return View(doctorVM);

            if (doctorVM.Image is not null)
                doctorVM.ImageName = DocumentSettings.UploadFile(doctorVM.Image, ImagesFolder);

            var doctor = _mapper.Map<Doctor>(doctorVM);
            var result = await _doctorService.CreateAsync(doctor);

            if (!result.Successeded)
            {
                if (doctorVM.Image is not null && doctorVM.ImageName is not null)
                    DocumentSettings.DeleteFile(doctorVM.ImageName, ImagesFolder);

                ModelState.AddModelError(string.Empty, result.Error!);
                return View(doctorVM);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await DoctorControllerHandlerAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
            => await DoctorControllerHandlerAsync(id, nameof(Edit));

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, DoctorViewModel doctorVM)
        {
            if (id != doctorVM.Id)
                return BadRequest();

            ValidateImage(doctorVM);

            if (!ModelState.IsValid)
                return View(doctorVM);

            string? oldImageName = null;

            if (doctorVM.Image is not null)
            {
                // Keep the old image name so the old file can be removed after a successful update.
                var existing = await _doctorService.GetByIdAsync(id);
                if (!existing.Successeded || existing.Data is null)
                    return NotFound();

                oldImageName = existing.Data.ImageName;
                doctorVM.ImageName = DocumentSettings.UploadFile(doctorVM.Image, ImagesFolder);
            }

            var doctor = _mapper.Map<Doctor>(doctorVM);
            var result = await _doctorService.UpdateAsync(doctor);

            if (!result.Successeded)
            {
                if (doctorVM.Image is not null && doctorVM.ImageName is not null)
                    DocumentSettings.DeleteFile(doctorVM.ImageName, ImagesFolder);

                ModelState.AddModelError(string.Empty, result.Error!);
                return View(doctorVM);
            }

            if (doctorVM.Image is not null && oldImageName is not null)
                DocumentSettings.DeleteFile(oldImageName, ImagesFolder);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
            => await DoctorControllerHandlerAsync(id, nameof(Delete));

        // Soft delete: the row is kept (IsDeleted = true), so the image file is kept too.
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _doctorService.DeleteAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private void ValidateImage(DoctorViewModel doctorVM)
        {
            if (doctorVM.Image is not null && !DocumentSettings.IsValidImage(doctorVM.Image, out var error))
                ModelState.AddModelError(nameof(DoctorViewModel.Image), error);
        }

        private async Task<IActionResult> DoctorControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _doctorService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var doctorVM = _mapper.Map<DoctorViewModel>(result.Data);

            return View(viewName, doctorVM);
        }
    }
}
