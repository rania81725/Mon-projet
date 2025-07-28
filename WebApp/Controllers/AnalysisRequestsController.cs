using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApp.Data;
using WebApp.Models;
using System.Linq;

namespace WebApp.Controllers
{
    public class AnalysisRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnalysisRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AnalysisRequests/Create
        public async Task<IActionResult> Create()
        {
            // Pour la liste déroulante des patients et docteurs
            ViewData["Patients"] = await _context.Patients.ToListAsync();
            ViewData["Doctors"] = await _context.Doctors.ToListAsync();
            return View();
        }

        // POST: AnalysisRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnalysisRequest analysisRequest)
        {
            if (ModelState.IsValid)
            {
                _context.Add(analysisRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");  // Ou une autre page de confirmation
            }

            // En cas d'erreur, recharger les listes
            ViewData["Patients"] = await _context.Patients.ToListAsync();
            ViewData["Doctors"] = await _context.Doctors.ToListAsync();
            return View(analysisRequest);
        }
    }
}
