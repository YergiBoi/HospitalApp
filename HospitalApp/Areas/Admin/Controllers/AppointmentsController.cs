using HospitalApp.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Areas.Admin.Controllers;

[Area("Admin")]
public class AppointmentsController : Controller
{
    private readonly HospitalContext _context;

    public AppointmentsController(HospitalContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Doctor)
            .OrderByDescending(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .ToListAsync();

        return View(appointments);
    }
}