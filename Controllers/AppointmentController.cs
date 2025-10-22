using SanVicente.Models;
using Microsoft.EntityFrameworkCore;

namespace SanVicente.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<EmailRegistration> EmailRegistrations { get; set; }
        public DbSet<EmailStatus> EmailStatuses { get; set; }
        public DbSet<AppointmentStatus> AppointmentStatuses { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Primary Keys
            modelBuilder.Entity<Doctor>().HasKey(d => d.Id);
            modelBuilder.Entity<Patient>().HasKey(p => p.Id);
            modelBuilder.Entity<Appointment>().HasKey(a => a.Id);
            modelBuilder.Entity<AppointmentStatus>().HasKey(s => s.Id);
            modelBuilder.Entity<EmailStatus>().HasKey(es => es.Id);
            modelBuilder.Entity<EmailRegistration>().HasKey(er => er.Id);

            // 🔹 Relaciones

            // Doctor - Appointments (1:N)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Patient - Appointments (1:N)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppointmentStatus - Appointments (1:N)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Status)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment - EmailRegistrations (1:N)
            modelBuilder.Entity<EmailRegistration>()
                .HasOne(er => er.Appointment)
                .WithMany(a => a.EmailRegistrations) // ✅ plural correcto
                .HasForeignKey(er => er.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // EmailStatus - EmailRegistrations (1:N)
            modelBuilder.Entity<EmailRegistration>()
                .HasOne(er => er.EmailStatus)
                .WithMany(es => es.EmailRegistrations)
                .HasForeignKey(er => er.EmailStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Configuración de propiedades

            modelBuilder.Entity<Doctor>()
                .Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Doctor>()
                .Property(d => d.Document)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Patient>()
                .Property(p => p.Document)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<AppointmentStatus>()
                .Property(s => s.Status)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<EmailStatus>()
                .Property(es => es.Status)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
