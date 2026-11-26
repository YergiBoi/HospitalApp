using HospitalApp.DataAccess;
using HospitalApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Areas.Patient.Controllers;

[Area("Patient")]
public class HistoryController : Controller
{
    private readonly HospitalContext _context;

    public HistoryController(HospitalContext context) => _context = context;

    public async Task<IActionResult> Index(string patientName)
    {
        if (string.IsNullOrEmpty(patientName)) return View(new PatientHistoryVM());

        var viewModel = new PatientHistoryVM
        {
            PatientName = patientName,
            PastAppointments = await _context.Appointments.Include(a => a.Doctor)
                .Where(a => a.PatientName == patientName && a.AppointmentDate < DateTime.Today)
                .OrderByDescending(a => a.AppointmentDate).ToListAsync(),
            UpcomingAppointments = await _context.Appointments.Include(a => a.Doctor)
                .Where(a => a.PatientName == patientName && a.AppointmentDate >= DateTime.Today)
                .OrderBy(a => a.AppointmentDate).ToListAsync()
        };
        return View(viewModel);
    }
}