using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reorientationn.Models;

namespace Reorientationn.Controllers
{
    public class ParcoursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParcoursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Parcours
        public async Task<IActionResult> Index(string searchString)
        {
            var parcours = _context.Parcours
                .Include(p => p.CoursParcours).ThenInclude(cp => cp.Cours)
                .Include(p => p.ChancesReo)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                parcours = parcours.Where(p => p.Intitule.Contains(searchString));

            var parcoursList = await parcours.OrderBy(p => p.Intitule).ToListAsync();
            return View(parcoursList);
        }

        // GET: Parcours/Create
        public IActionResult Create()
        {
            ViewBag.TousCours = _context.Cours.OrderBy(c => c.Titre).ToList();
            return View();
        }

        // POST: Parcours/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Intitule,Description,FormulaScore")] Parcours parcours,
            List<int> coursSelectionnes)
        {
            ModelState.Remove("CoursParcours");
            ModelState.Remove("ChancesReo");

            if (ModelState.IsValid)
            {
                _context.Add(parcours);
                await _context.SaveChangesAsync();

                if (coursSelectionnes != null && coursSelectionnes.Any())
                {
                    foreach (var coursId in coursSelectionnes)
                    {
                        _context.CoursParcours.Add(new CoursParcours
                        {
                            CoursId = coursId,
                            ParcoursId = parcours.Id
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = $"Parcours '{parcours.Intitule}' créé avec succès !";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TousCours = _context.Cours.OrderBy(c => c.Titre).ToList();
            return View(parcours);
        }

        // GET: Parcours/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var parcours = await _context.Parcours
                .Include(p => p.CoursParcours).ThenInclude(cp => cp.Cours)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parcours == null) return NotFound();

            return View(parcours);
        }

        // GET: Parcours/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var parcours = await _context.Parcours
                .Include(p => p.CoursParcours)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parcours == null) return NotFound();

            ViewBag.TousCours = _context.Cours.OrderBy(c => c.Titre).ToList();
            ViewBag.CoursSelectionnes = parcours.CoursParcours.Select(cp => cp.CoursId).ToList();

            return View(parcours);
        }

        // POST: Parcours/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Intitule,Description,FormulaScore")] Parcours parcours,
            List<int> coursSelectionnes)
        {
            if (id != parcours.Id) return NotFound();

            ModelState.Remove("CoursParcours");
            ModelState.Remove("ChancesReo");

            if (ModelState.IsValid)
            {
                _context.Update(parcours);

                var anciensCP = _context.CoursParcours.Where(cp => cp.ParcoursId == id);
                _context.CoursParcours.RemoveRange(anciensCP);

                if (coursSelectionnes != null)
                    foreach (var coursId in coursSelectionnes)
                        _context.CoursParcours.Add(new CoursParcours { CoursId = coursId, ParcoursId = id });

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Parcours '{parcours.Intitule}' modifié avec succès !";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TousCours = _context.Cours.OrderBy(c => c.Titre).ToList();
            ViewBag.CoursSelectionnes = coursSelectionnes ?? new List<int>();
            return View(parcours);
        }

        // GET: Parcours/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var parcours = await _context.Parcours
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parcours == null) return NotFound();

            return View(parcours);
        }

        // POST: Parcours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var parcours = await _context.Parcours.FindAsync(id);
            if (parcours != null)
            {
                var cp = _context.CoursParcours.Where(x => x.ParcoursId == id);
                _context.CoursParcours.RemoveRange(cp);
                _context.Parcours.Remove(parcours);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Parcours supprimé avec succès.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}