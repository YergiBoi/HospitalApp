using HospitalApp.Models;

namespace HospitalApp.ViewModels;

public class DoctorScheduleVM
{
    public Doctor Doctor { get; set; } = null!;
    public List<Appointment> TodayAppointments { get; set; } = new();
    public List<Appointment> WeekAppointments { get; set; } = new();
    public DateTime SelectedDate { get; set; } = DateTime.Today;
}