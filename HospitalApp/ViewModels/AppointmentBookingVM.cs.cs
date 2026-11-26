using HospitalApp.Models;

namespace HospitalApp.ViewModels;

public class AppointmentBookingVM
{
    public Doctor? Doctor { get; set; }
    public List<TimeSlot> AvailableSlots { get; set; } = new();
    public Appointment Appointment { get; set; } = new();
}

public class TimeSlot
{
    public TimeSpan Time { get; set; }
    public bool IsAvailable { get; set; }
    public string DisplayTime => Time.ToString(@"hh\:mm");
}