using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize]
public class AnalysisRequestsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnalysisRequestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: AnalysisRequests
    public async Task<IActionResult> Index()
    {
        var requests = await _context.AnalysisRequests
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .ToListAsync();

        return View(requests);
    }


    // GET: AnalysisRequests/Create
    public IActionResult Create()
    {
        ViewData["Patients"] = _context.Patients.ToList();
        ViewData["Doctors"] = _context.Doctors.ToList();
        return View();
    }

    // POST: AnalysisRequests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Code,PatientId,DoctorId,Description,Status")] AnalysisRequestViewModel analysisRequest)
    {
        if (ModelState.IsValid)
        {
            analysisRequest.RequestDate = DateTime.Now;
            _context.AnalysisRequests.Add(new AnalysisRequest
            {
                DoctorId = analysisRequest.DoctorId,
                PatientId = analysisRequest.PatientId,
                Code = analysisRequest.Code,
                Description = analysisRequest.Description,
                RequestDate = analysisRequest.RequestDate,
                Status = analysisRequest.Status
            });
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "La demande d'analyse a été envoyée avec succès.";
            return RedirectToAction("Index", "AnalysisRequests");

        }

        // Si échec, recharger les listes pour la vue
        ViewData["Patients"] = _context.Patients.ToList();
        ViewData["Doctors"] = _context.Doctors.ToList();
        return View(analysisRequest);
    }

    // GET: AnalysisRequests/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var request = await _context.AnalysisRequests
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (request == null) return NotFound();

        return View(request);
    }

    // GET: AnalysisRequests/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var request = await _context.AnalysisRequests
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (request == null) return NotFound();

        return View(request);
    }

    // POST: AnalysisRequests/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var request = await _context.AnalysisRequests.FindAsync(id);
        if (request != null)
        {
            _context.AnalysisRequests.Remove(request);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
