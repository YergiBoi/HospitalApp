namespace HospitalApp.Utilities;

public static class ValidationHelpers
{
    
    public static bool IsWorkingDay(DateTime date)
    {
        DayOfWeek day = date.DayOfWeek;
        return day != DayOfWeek.Friday && day != DayOfWeek.Saturday;
    }

    public static bool IsValidTimeSlot(TimeSpan time)
    {
        if (time < new TimeSpan(9, 0, 0) || time > new TimeSpan(17, 0, 0))
            return false;

        return time.Minutes == 0 || time.Minutes == 30;
    }

    public static List<TimeSpan> GenerateTimeSlots()
    {
        var slots = new List<TimeSpan>();
        for (int hour = 9; hour <= 16; hour++)
        {
            slots.Add(new TimeSpan(hour, 0, 0));
            slots.Add(new TimeSpan(hour, 30, 0));
        }
        slots.Add(new TimeSpan(17, 0, 0));
        return slots;
    }

    public static bool IsPastAppointment(DateTime date, TimeSpan time)
    {
        var appointmentDateTime = date.Date + time;
        return appointmentDateTime < DateTime.Now;
    }
}