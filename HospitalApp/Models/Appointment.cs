using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public string PatientName { get; set; } = string.Empty;

    [Required]
    public DateTime AppointmentDate { get; set; }

    [Required]
    public TimeSpan AppointmentTime { get; set; }

    public string? Notes { get; set; }

    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
}