using HospitalApp.DataAccess.Configurations;
using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace HospitalApp.DataAccess;

public class HospitalContext : DbContext
{
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=HospitalApp;Integrated Security=True;Trust Server Certificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DoctorEntityTypeConfiguration).Assembly);

        
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr. Ahmed Fathy", Specialization = "Cardiology" },
            new Doctor { Id = 2, Name = "Dr. Sara Mostafa", Specialization = "Dermatology" },
            new Doctor { Id = 3, Name = "Dr. Mohamed Ali", Specialization = "Pediatrics" },
            new Doctor { Id = 4, Name = "Dr. Fatima Hassan", Specialization = "Neurology" },
            new Doctor { Id = 5, Name = "Dr. Omar Khalil", Specialization = "Orthopedics" },
            new Doctor { Id = 6, Name = "Dr. Layla Mahmoud", Specialization = "General Practice" }
        );
    }
}