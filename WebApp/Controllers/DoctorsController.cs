using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace WebApp.Controllers
{
    public class DoctorsController : Controller
    {
        private static List<Doctor> _doctors = new();
        private static int _nextId = 1;

        public IActionResult Index()
        {
            return View(_doctors);
        }

        public IActionResult Details(int id)
        {
            var doctor = _doctors.FirstOrDefault(d => d.Id == id);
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
        public IActionResult Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                doctor.Id = _nextId++;
                _doctors.Add(doctor);
                // Optionally, you could save to a database here
                TempData["SuccessMessage"] = "Doctor created successfully!";
                ModelState.Clear(); // Clear the model state to allow for new entry
                doctor = new Doctor(); // Reset the doctor object for a new entry
                ViewBag.Message = "Doctor created successfully!";
                return RedirectToAction("Index");
            }
            return View(doctor);
        }

        public IActionResult Edit(int id)
        {
            var doctor = _doctors.FirstOrDefault(d => d.Id == id);
            if (doctor == null)
                return NotFound();
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                var existing = _doctors.FirstOrDefault(d => d.Id == doctor.Id);
                if (existing == null)
                    return NotFound();

                existing.FullName = doctor.FullName;
                existing.Email = doctor.Email;
                existing.PhoneNumber = doctor.PhoneNumber;
                existing.Specialty = doctor.Specialty;

                return RedirectToAction("Index");
            }
            return View(doctor);
        }

        public IActionResult Delete(int id)
        {
            var doctor = _doctors.FirstOrDefault(d => d.Id == id);
            if (doctor == null)
                return NotFound();

            _doctors.Remove(doctor);
            return RedirectToAction("Index");
        }
    }
}

