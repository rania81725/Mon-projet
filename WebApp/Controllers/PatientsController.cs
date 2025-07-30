using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }
        // Affiche la liste des patients
        public async Task<IActionResult> Index()
        {
            var patients = await _context.Patients.ToListAsync();
            return View(patients);
        }

        // Affiche le formulaire d'ajout (GET)
        [HttpGet]
        public IActionResult Create()
        {
            Patient patient = new Patient();
            return View(patient);
        }

        // Traite l'ajout d'un patient (POST)
        [HttpPost]
        public async Task<IActionResult> Create(Patient patient)
        {
            Debug.WriteLine("Create POST appelé");
            if (ModelState.IsValid)
            {
                await _context.Patients.AddAsync(patient);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Patient ajouté avec succès !";
                ViewBag.Message = "Patient ajouté avec succès!";
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Message = "Erreur lors ajout patient!";

            }
            return View();
        }


        // Affiche les détails d'un patient
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // Affiche le formulaire de modification
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // Traite la modification
        [HttpPost]
        public async Task<IActionResult> Edit(Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Update(patient);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Patient modifié avec succès !";
                return RedirectToAction("Index");
            }

            return View(patient);
        }

        // Supprime un patient
        public async Task<IActionResult> Delete(int id)
        {
            var patient =await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
                return NotFound();

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Patient supprimé avec succès !";
            return RedirectToAction("Index");
        }
    }
}
