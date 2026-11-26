using HospitalApp.DataAccess;
using HospitalApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Areas.Doctor.Controllers;

[Area("Doctor")]
public class ScheduleController : Controller
{
    private readonly HospitalContext _context;

    public ScheduleController(HospitalContext context) => _context = context;

    public async Task<IActionResult> Index(int doctorId, DateTime? date)
    {
        var selectedDate = date ?? DateTime.Today;

        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return NotFound();

        var viewModel = new DoctorScheduleVM
        {
            Doctor = doctor,
            SelectedDate = selectedDate,
            TodayAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate == selectedDate)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync(),
            WeekAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId &&
                           a.AppointmentDate >= selectedDate &&
                           a.AppointmentDate < selectedDate.AddDays(7))
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToListAsync()
        };

        return View(viewModel);
    }
}