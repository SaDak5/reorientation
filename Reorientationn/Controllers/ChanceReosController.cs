using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reorientationn.Models;

namespace Reorientationn.Controllers
{
    public class ChanceReosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChanceReosController(ApplicationDbContext context)
        {
            _context = context;
        }

        private float CalculerFG(ICollection<NoteMatiere> notes)
        {
            float fg = 0;
            if (notes != null)
                foreach (var note in notes)
                    fg += note.Note * note.Coefficient;
            return fg;
        }

        // GET: ChanceReos
        public async Task<IActionResult> Index(int? parcoursId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (userRole == "Etudiant" && !userId.HasValue)
                return RedirectToAction("Login", "Account");

            float fg = 0;

            if (userRole == "Etudiant" && userId.HasValue)
            {
                var etudiant = await _context.Etudiants
                    .Include(e => e.Notes)
                    .FirstOrDefaultAsync(e => e.Id == userId.Value);

                fg = CalculerFG(etudiant?.Notes);
                ViewBag.FGEtudiant = fg;

                if (parcoursId.HasValue)
                {
                    var chanceReoExistante = await _context.ChancesReo
                        .FirstOrDefaultAsync(c => c.EtudiantId == userId.Value
                                               && c.ParcoursId == parcoursId.Value);

                    if (chanceReoExistante == null)
                    {
                        _context.ChancesReo.Add(new ChanceReo
                        {
                            EtudiantId = userId.Value,
                            ParcoursId = parcoursId.Value,
                            Score = fg,
                            PlusParcours = 0,
                            ScoreParcours = fg
                        });
                    }
                    else
                    {
                        chanceReoExistante.Score = fg;
                        chanceReoExistante.ScoreParcours = fg + chanceReoExistante.PlusParcours;
                        _context.ChancesReo.Update(chanceReoExistante);
                    }

                    await _context.SaveChangesAsync();
                }
            }

            var query = _context.ChancesReo
                .Include(c => c.Etudiant)
                .Include(c => c.Parcours)
                .AsQueryable();

            if (userRole == "Etudiant" && userId.HasValue)
                query = query.Where(c => c.EtudiantId == userId.Value);

            var chancesReo = await query.ToListAsync();

            if (parcoursId.HasValue)
            {
                ViewBag.ParcoursActifId = parcoursId.Value;
                var parcours = await _context.Parcours.FindAsync(parcoursId.Value);
                ViewBag.FormulaScore = parcours?.FormulaScore;
                ViewBag.ParcoursIntitule = parcours?.Intitule;
            }

            return View(chancesReo);
        }

        // POST: ChanceReos/SaisirPlusParcours
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaisirPlusParcours(int chanceReoId, string plusParcoursStr)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            // Parser avec InvariantCulture pour accepter virgule ET point
            float plusParcours = 0;
            if (!string.IsNullOrWhiteSpace(plusParcoursStr))
            {
                plusParcoursStr = plusParcoursStr.Replace(',', '.');
                float.TryParse(plusParcoursStr,
                               System.Globalization.NumberStyles.Any,
                               System.Globalization.CultureInfo.InvariantCulture,
                               out plusParcours);
            }

            var chanceReo = await _context.ChancesReo
                .Include(c => c.Etudiant).ThenInclude(e => e.Notes)
                .FirstOrDefaultAsync(c => c.Id == chanceReoId);

            if (chanceReo == null)
            {
                TempData["Error"] = "Entrée introuvable.";
                return RedirectToAction(nameof(Index));
            }

            if (userRole == "Etudiant" && chanceReo.EtudiantId != userId.Value)
            {
                TempData["Error"] = "Action non autorisée.";
                return RedirectToAction(nameof(Index));
            }

            float fg = CalculerFG(chanceReo.Etudiant?.Notes);

            chanceReo.Score = fg;
            chanceReo.PlusParcours = plusParcours;
            chanceReo.ScoreParcours = fg + plusParcours;

            _context.ChancesReo.Update(chanceReo);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Score calculé : {fg:F2} + {plusParcours:F2} = {chanceReo.ScoreParcours:F2}";
            return RedirectToAction(nameof(Index), new { parcoursId = chanceReo.ParcoursId });
        }

        // POST: ChanceReos/CalculateScore
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CalculateScore(int parcoursId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                TempData["Error"] = "Veuillez vous connecter";
                return RedirectToAction("Login", "Account");
            }

            var etudiant = await _context.Etudiants
                .Include(e => e.Notes)
                .FirstOrDefaultAsync(e => e.Id == userId.Value);

            if (etudiant == null)
            {
                TempData["Error"] = "Étudiant introuvable";
                return RedirectToAction("Index", "Parcours");
            }

            var parcours = await _context.Parcours.FirstOrDefaultAsync(p => p.Id == parcoursId);
            if (parcours == null)
            {
                TempData["Error"] = "Parcours non trouvé";
                return RedirectToAction("Index", "Parcours");
            }

            float fg = CalculerFG(etudiant.Notes);

            var chanceReo = await _context.ChancesReo
                .FirstOrDefaultAsync(c => c.EtudiantId == etudiant.Id && c.ParcoursId == parcours.Id);

            if (chanceReo == null)
            {
                _context.ChancesReo.Add(new ChanceReo
                {
                    EtudiantId = etudiant.Id,
                    ParcoursId = parcours.Id,
                    Score = fg,
                    PlusParcours = 0,
                    ScoreParcours = fg
                });
            }
            else
            {
                chanceReo.Score = fg;
                chanceReo.ScoreParcours = fg + chanceReo.PlusParcours;
                _context.ChancesReo.Update(chanceReo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { parcoursId = parcours.Id });
        }

        // GET: ChanceReos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var chanceReo = await _context.ChancesReo
                .Include(c => c.Etudiant)
                .Include(c => c.Parcours)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (chanceReo == null) return NotFound();

            return View(chanceReo);
        }

        // GET: ChanceReos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var chanceReo = await _context.ChancesReo
                .Include(c => c.Etudiant)
                .Include(c => c.Parcours)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (chanceReo == null) return NotFound();

            return View(chanceReo);
        }

        // POST: ChanceReos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chanceReo = await _context.ChancesReo.FindAsync(id);
            if (chanceReo != null)
            {
                _context.ChancesReo.Remove(chanceReo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Score supprimé avec succès";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}