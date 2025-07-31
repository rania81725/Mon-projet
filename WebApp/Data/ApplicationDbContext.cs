using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } // Non-nullable property
        public DbSet<Patient> Patients { get; set; } // Non-nullable property


        public DbSet<Doctor> Doctors { get; set; } // Non-nullable property


        public DbSet<AnalysisRequest> AnalysisRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>()
                    .HasMany(e => e.AnalysisRequests)
                    .WithOne(e => e.Doctor)
                    .HasForeignKey(e => e.DoctorId)
                    .HasPrincipalKey(e => e.Id);

            modelBuilder.Entity<Patient>()
                    .HasMany(e => e.AnalysisRequests)
                    .WithOne(e => e.Patient)
                    .HasForeignKey(e => e.PatientId)
                    .HasPrincipalKey(e => e.Id);

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FullName = "Admin", Password = "123" , Email="admin@gmail.com"}
            );
        }



    }
}
