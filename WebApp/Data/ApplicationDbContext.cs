using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; } // Non-nullable property


        public DbSet<Doctor> Doctors { get; set; } // Non-nullable property


        public DbSet<AnalysisRequest> AnalysisRequests { get; set; }


    }
}
