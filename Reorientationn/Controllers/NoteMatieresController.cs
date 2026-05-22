using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Reorientationn.Models;
using Reorientationn.Helpers;

namespace Reorientationn.Controllers
{
    public class NoteMatieresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NoteMatieresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: NoteMatieres
        // GET: NoteMatieres
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (userRole == "Etudiant")
            {
                var notes = await _context.NoteMatieres
                    .Include(n => n.Etudiant)
                    .Where(n => n.EtudiantId == userId)
                    .ToListAsync();

                // Calculer la somme des notes pondérées (FG)
                float sommePondere = 0;
                foreach (var n in notes)
                {
                    sommePondere += n.Note * n.Coefficient;
                }

                // FG = somme des notes pondérées (pas de division)
                ViewBag.FG = sommePondere;

                return View(notes);
            }
            else if (userRole == "Admin" || userRole == "Enseignant")
            {
                var notes = await _context.NoteMatieres
                    .Include(n => n.Etudiant)
                    .ToListAsync();
                return View(notes);
            }

            return RedirectToAction("Login", "Account");
        }

        // GET: NoteMatieres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            var noteMatiere = await _context.NoteMatieres
                .Include(n => n.Etudiant)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (noteMatiere == null)
            {
                return NotFound();
            }

            if (userRole == "Etudiant" && noteMatiere.EtudiantId != userId)
            {
                return Forbid();
            }

            return View(noteMatiere);
        }

        // GET: NoteMatieres/Create
        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (userRole == "Etudiant")
            {
                var etudiant = await _context.Etudiants.FindAsync(userId);
                if (etudiant != null)
                {
                    ViewBag.EtudiantNom = $"{etudiant.Prenom} {etudiant.Nom}";
                    ViewBag.EtudiantId = userId;
                    ViewBag.TypeBac = etudiant.Section;

                    // Récupérer les matières déjà notées
                    var matieresExistantes = await _context.NoteMatieres
                        .Where(n => n.EtudiantId == userId)
                        .Select(n => n.NomMatiere)
                        .ToListAsync();

                    // Matières disponibles selon le type de bac
                    var matieresDisponibles = MatiereBacHelper.MatieresParBac.ContainsKey(etudiant.Section)
                        ? MatiereBacHelper.MatieresParBac[etudiant.Section]
                        : new List<string>();

                    ViewBag.MatieresDisponibles = matieresDisponibles.Except(matieresExistantes).ToList();
                }
            }
            else
            {
                ViewData["EtudiantId"] = new SelectList(_context.Etudiants, "Id", "Email");
            }

            return View();
        }

        // POST: NoteMatieres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NomMatiere,Note,Coefficient,EtudiantId")] NoteMatiere noteMatiere)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userRole == "Etudiant")
            {
                noteMatiere.EtudiantId = userId.Value;
            }

            if (ModelState.IsValid)
            {
                if (noteMatiere.Note < 0 || noteMatiere.Note > 20)
                {
                    ModelState.AddModelError("Note", "La note doit être comprise entre 0 et 20");
                    return await PrepareCreateView(noteMatiere);
                }

                if (noteMatiere.Coefficient <= 0)
                {
                    ModelState.AddModelError("Coefficient", "Le coefficient doit être supérieur à 0");
                    return await PrepareCreateView(noteMatiere);
                }

                var noteExistante = await _context.NoteMatieres
                    .AnyAsync(n => n.EtudiantId == noteMatiere.EtudiantId && n.NomMatiere == noteMatiere.NomMatiere);

                if (noteExistante)
                {
                    ModelState.AddModelError("NomMatiere", "Cette matière a déjà une note pour cet étudiant");
                    return await PrepareCreateView(noteMatiere);
                }

                _context.Add(noteMatiere);
                await _context.SaveChangesAsync();

                await RecalculerTousLesScores(noteMatiere.EtudiantId);

                TempData["Success"] = "Note ajoutée avec succès !";
                return RedirectToAction(nameof(Index));
            }

            return await PrepareCreateView(noteMatiere);
        }

        // GET: NoteMatieres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            var noteMatiere = await _context.NoteMatieres.FindAsync(id);
            if (noteMatiere == null)
            {
                return NotFound();
            }

            if (userRole == "Etudiant" && noteMatiere.EtudiantId != userId)
            {
                return Forbid();
            }

            if (userRole == "Etudiant")
            {
                var etudiant = await _context.Etudiants.FindAsync(userId);
                ViewBag.EtudiantNom = $"{etudiant.Prenom} {etudiant.Nom}";
                ViewBag.TypeBac = etudiant.Section;
            }
            else
            {
                ViewData["EtudiantId"] = new SelectList(_context.Etudiants, "Id", "Email", noteMatiere.EtudiantId);
            }

            return View(noteMatiere);
        }

        // POST: NoteMatieres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NomMatiere,Note,Coefficient,EtudiantId")] NoteMatiere noteMatiere)
        {
            if (id != noteMatiere.Id)
            {
                return NotFound();
            }

            var userRole = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userRole == "Etudiant" && noteMatiere.EtudiantId != userId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                if (noteMatiere.Note < 0 || noteMatiere.Note > 20)
                {
                    ModelState.AddModelError("Note", "La note doit être comprise entre 0 et 20");
                    return View(noteMatiere);
                }

                if (noteMatiere.Coefficient <= 0)
                {
                    ModelState.AddModelError("Coefficient", "Le coefficient doit être supérieur à 0");
                    return View(noteMatiere);
                }

                try
                {
                    _context.Update(noteMatiere);
                    await _context.SaveChangesAsync();

                    await RecalculerTousLesScores(noteMatiere.EtudiantId);

                    TempData["Success"] = "Note modifiée avec succès !";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NoteMatiereExists(noteMatiere.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            if (userRole == "Etudiant")
            {
                var etudiant = await _context.Etudiants.FindAsync(userId);
                ViewBag.EtudiantNom = $"{etudiant.Prenom} {etudiant.Nom}";
                ViewBag.TypeBac = etudiant.Section;
            }
            else
            {
                ViewData["EtudiantId"] = new SelectList(_context.Etudiants, "Id", "Email", noteMatiere.EtudiantId);
            }

            return View(noteMatiere);
        }

        // GET: NoteMatieres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            var noteMatiere = await _context.NoteMatieres
                .Include(n => n.Etudiant)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (noteMatiere == null)
            {
                return NotFound();
            }

            if (userRole == "Etudiant" && noteMatiere.EtudiantId != userId)
            {
                return Forbid();
            }

            return View(noteMatiere);
        }

        // POST: NoteMatieres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var noteMatiere = await _context.NoteMatieres.FindAsync(id);

            if (noteMatiere != null)
            {
                var etudiantId = noteMatiere.EtudiantId;
                _context.NoteMatieres.Remove(noteMatiere);
                await _context.SaveChangesAsync();

                await RecalculerTousLesScores(etudiantId);

                TempData["Success"] = "Note supprimée avec succès !";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: NoteMatieres/MesNotes
        public async Task<IActionResult> MesNotes()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var notes = await _context.NoteMatieres
                .Where(n => n.EtudiantId == userId)
                .OrderBy(n => n.NomMatiere)
                .ToListAsync();

            var etudiant = await _context.Etudiants.FindAsync(userId);
            ViewBag.EtudiantNom = $"{etudiant.Prenom} {etudiant.Nom}";
            ViewBag.TypeBac = etudiant.Section;

            // FG = somme pondérée brute (pas de division)
            float fg = etudiant?.FG ?? 0;

            ViewBag.FG = fg;
            ViewBag.ScoreMoyen = fg;

            return View(notes);
        }

        // ── Helpers privés ────────────────────────────────────────────────────

        private async Task<IActionResult> PrepareCreateView(NoteMatiere noteMatiere)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userRole == "Etudiant")
            {
                var etudiant = await _context.Etudiants.FindAsync(userId);
                if (etudiant != null)
                {
                    ViewBag.EtudiantNom = $"{etudiant.Prenom} {etudiant.Nom}";
                    ViewBag.EtudiantId = userId;
                    ViewBag.TypeBac = etudiant.Section;

                    var matieresExistantes = await _context.NoteMatieres
                        .Where(n => n.EtudiantId == userId)
                        .Select(n => n.NomMatiere)
                        .ToListAsync();

                    var matieresDisponibles = MatiereBacHelper.MatieresParBac.ContainsKey(etudiant.Section)
                        ? MatiereBacHelper.MatieresParBac[etudiant.Section]
                        : new List<string>();

                    ViewBag.MatieresDisponibles = matieresDisponibles.Except(matieresExistantes).ToList();
                }
            }
            else
            {
                ViewData["EtudiantId"] = new SelectList(_context.Etudiants, "Id", "Email", noteMatiere.EtudiantId);
            }

            return View(noteMatiere);
        }

        private async Task RecalculerTousLesScores(int etudiantId)
        {
            var etudiant = await _context.Etudiants
                .Include(e => e.Notes)
                .FirstOrDefaultAsync(e => e.Id == etudiantId);

            if (etudiant == null) return;

            // FG = somme pondérée brute (∑ Note × Coefficient) - PAS DE DIVISION
            float sommePondere = 0;

            if (etudiant.Notes != null && etudiant.Notes.Any())
            {
                foreach (var note in etudiant.Notes)
                {
                    sommePondere += note.Note * note.Coefficient;
                }
            }

            // Mettre à jour le FG de l'étudiant
            etudiant.FG = sommePondere;
            _context.Etudiants.Update(etudiant);

            // Mise à jour des ChancesReo pour chaque parcours
            var tousLesParcours = await _context.Parcours.ToListAsync();

            foreach (var parcours in tousLesParcours)
            {
                var chanceReo = await _context.ChancesReo
                    .FirstOrDefaultAsync(cr => cr.EtudiantId == etudiantId && cr.ParcoursId == parcours.Id);

                if (chanceReo == null)
                {
                    _context.ChancesReo.Add(new ChanceReo(etudiantId, parcours.Id, sommePondere));
                }
                else
                {
                    chanceReo.Score = sommePondere;
                    _context.ChancesReo.Update(chanceReo);
                }
            }

            await _context.SaveChangesAsync();
        }

        private bool NoteMatiereExists(int id)
        {
            return _context.NoteMatieres.Any(e => e.Id == id);
        }
    }
}