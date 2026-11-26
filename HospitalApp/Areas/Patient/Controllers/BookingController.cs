using HospitalApp.DataAccess;
using HospitalApp.Models;
using HospitalApp.Utilities;
using HospitalApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Areas.Patient.Controllers;

[Area("Patient")]
public class BookingController : Controller
{
    private readonly HospitalContext _context;

    public BookingController(HospitalContext context) => _context = context;

    public async Task<IActionResult> SelectDoctor()
    {
        var doctors = await _context.Doctors.Where(d => d.IsActive).ToListAsync();
        return View(doctors);
    }

    public async Task<IActionResult> BookAppointment(int doctorId)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return NotFound();

        var viewModel = new AppointmentBookingVM
        {
            Doctor = doctor,
            AvailableSlots = ValidationHelpers.GenerateTimeSlots()
                .Select(t => new TimeSlot { Time = t, IsAvailable = true }).ToList()
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BookAppointment(AppointmentBookingVM viewModel)
    {
        if (!ModelState.IsValid)
        {
            viewModel.Doctor = await _context.Doctors.FindAsync(viewModel.Appointment.DoctorId);
            viewModel.AvailableSlots = ValidationHelpers.GenerateTimeSlots()
                .Select(t => new TimeSlot { Time = t, IsAvailable = true }).ToList();
            return View(viewModel);
        }

        if (!ValidationHelpers.IsWorkingDay(viewModel.Appointment.AppointmentDate))
        {
            ModelState.AddModelError("Appointment.AppointmentDate", "Appointments are only available Sunday-Thursday.");
        }
        else if (!ValidationHelpers.IsValidTimeSlot(viewModel.Appointment.AppointmentTime))
        {
            ModelState.AddModelError("Appointment.AppointmentTime", "Select a valid 30-minute slot.");
        }
        else if (ValidationHelpers.IsPastAppointment(viewModel.Appointment.AppointmentDate, viewModel.Appointment.AppointmentTime))
        {
            ModelState.AddModelError("Appointment.AppointmentDate", "Cannot book past appointments.");
        }

        if (!ModelState.IsValid)
        {
            viewModel.Doctor = await _context.Doctors.FindAsync(viewModel.Appointment.DoctorId);
            viewModel.AvailableSlots = ValidationHelpers.GenerateTimeSlots()
                .Select(t => new TimeSlot { Time = t, IsAvailable = true }).ToList();
            return View(viewModel);
        }

        var exists = await _context.Appointments.AnyAsync(a =>
            a.DoctorId == viewModel.Appointment.DoctorId &&
            a.AppointmentDate == viewModel.Appointment.AppointmentDate &&
            a.AppointmentTime == viewModel.Appointment.AppointmentTime);

        if (exists)
        {
            ModelState.AddModelError("", "This time slot is already booked.");
            viewModel.Doctor = await _context.Doctors.FindAsync(viewModel.Appointment.DoctorId);
            viewModel.AvailableSlots = ValidationHelpers.GenerateTimeSlots()
                .Select(t => new TimeSlot { Time = t, IsAvailable = true }).ToList();
            return View(viewModel);
        }

        _context.Appointments.Add(viewModel.Appointment);
        await _context.SaveChangesAsync();
        return RedirectToAction("Confirmation", new { id = viewModel.Appointment.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var appointment = await _context.Appointments.Include(a => a.Doctor).FirstOrDefaultAsync(a => a.Id == id);
        if (appointment == null) return NotFound();
        return View(appointment);
    }

    public async Task<IActionResult> GetBookedSlots(int doctorId, DateTime date)
    {
        var bookedSlots = await _context.Appointments
            .Where(a => a.DoctorId == doctorId && a.AppointmentDate == date)
            .Select(a => a.AppointmentTime)
            .ToListAsync();
        return Json(bookedSlots);
    }
}