using HospitalApp.Models;

namespace HospitalApp.ViewModels;

public class PatientHistoryVM
{
    public string PatientName { get; set; } = string.Empty;
    public List<Appointment> PastAppointments { get; set; } = new();
    public List<Appointment> UpcomingAppointments { get; set; } = new();
}