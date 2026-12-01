using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HealthCare.PL.Controllers
{
    public class AppointmentsController : Controller
    {
        private const int PageSize = 10;
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IMapper _mapper;

        public AppointmentsController(
            IAppointmentService appointmentService,
            IPatientService patientService,
            IDoctorService doctorService,
            IMapper mapper)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchValue, DateTime? dateFrom, DateTime? dateTo, int pageIndex = 1)
        {
            var result = await _appointmentService.GetAllAsync(searchValue, dateFrom, dateTo, pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            var appointments = _mapper.Map<IEnumerable<AppointmentViewModel>>(result.Data);
            var model = PaginatedList<AppointmentViewModel>.Create(appointments, result.Data.TotalCount, result.Data.PageIndex, PageSize);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View(new AppointmentViewModel { AppointmentDate = DateTime.Today.AddDays(1).AddHours(9) });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentViewModel appointmentVM)
        {
            if (!ModelState.IsValid)
            {
                await LoadListsAsync();
                return View(appointmentVM);
            }

            var result = await _appointmentService.CreateAsync(_mapper.Map<Appointment>(appointmentVM));

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await LoadListsAsync();
                return View(appointmentVM);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await AppointmentControllerHandlerAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
            => await AppointmentControllerHandlerAsync(id, nameof(Edit));

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, AppointmentViewModel appointmentVM)
        {
            if (id != appointmentVM.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _appointmentService.UpdateAsync(_mapper.Map<Appointment>(appointmentVM));

                if (result.Successeded)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, result.Error!);
            }

            await LoadListsAsync();
            return View(appointmentVM);
        }

        public async Task<IActionResult> Delete(int? id)
            => await AppointmentControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.DeleteAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> AppointmentControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            if (viewName == nameof(Edit))
                await LoadListsAsync();

            return View(viewName, _mapper.Map<AppointmentViewModel>(result.Data));
        }

        // Fills the Patient and Doctor drop-down lists.
        private async Task LoadListsAsync()
        {
            IEnumerable<Patient> patients =
                (await _patientService.GetAllAsync(null, 1, int.MaxValue)).Data ?? Enumerable.Empty<Patient>();
            IEnumerable<Doctor> doctors =
                (await _doctorService.GetAllAsync(null, 1, int.MaxValue)).Data ?? Enumerable.Empty<Doctor>();

            ViewBag.Patients = patients.Select(p => new SelectListItem(p.Name, p.Id.ToString())).ToList();
            ViewBag.Doctors = doctors
                .Select(d => new SelectListItem($"{d.Name} ({d.Specialization})", d.Id.ToString()))
                .ToList();
        }
    }
}
