using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Migrations;
using Microsoft.AspNetCore.Authorization;

namespace WebApp.Controllers
{
    [Authorize]
    public class DoctorsController : Controller
      
    {
        private readonly ApplicationDbContext _context;
        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var doctors = await _context.Doctors.ToListAsync();

            return View(doctors);
        }

        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id);
            if (doctor == null)
                return NotFound();
            return View(doctor);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                
                await _context.Doctors.AddAsync(doctor);
                await _context.SaveChangesAsync();

                // Optionally, you could save to a database here
                TempData["SuccessMessage"] = "Doctor created successfully!";
                ModelState.Clear(); // Clear the model state to allow for new entry
                doctor = new Doctor(); // Reset the doctor object for a new entry
                ViewBag.Message = "Doctor created successfully!";
                return RedirectToAction("Index");
            }
            return View(doctor);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id);
            if (doctor == null)
                return NotFound();
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                var existing = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == doctor.Id);
                if (existing == null)
                    return NotFound();

                existing.FullName = doctor.FullName;
                existing.Email = doctor.Email;
                existing.PhoneNumber = doctor.PhoneNumber;
                existing.Specialty = doctor.Specialty;
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(doctor);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id);
            if (doctor == null)
                return NotFound();

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
