using System.Collections.Generic;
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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>().HasData(
                new User { Id = 1, FullName = "Admin", Password = "123" , Email="admin@gmail.com"}
            );
        }

    }
}
