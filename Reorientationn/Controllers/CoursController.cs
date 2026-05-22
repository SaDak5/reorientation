using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Reorientationn.Models;

namespace Reorientationn.Controllers
{
    public class CoursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cours
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Cours.Include(c => c.Enseignant);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Cours/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var cours = await _context.Cours
                .Include(c => c.Enseignant)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cours == null) return NotFound();

            return View(cours);
        }

        // GET: Cours/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cours/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Titre,Description")] Cours cours,
            IFormFile fichierPDF)
        {
            // Récupérer l'enseignant connecté depuis la session
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            cours.EnseignantId = userId.Value;

            // ===== GESTION DU FICHIER PDF =====
            if (fichierPDF != null && fichierPDF.Length > 0)
            {
                if (fichierPDF.ContentType != "application/pdf")
                {
                    ModelState.AddModelError("", "Le fichier doit être un PDF.");
                }
                else
                {
                    var dossier = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "pdfs");
                    if (!Directory.Exists(dossier))
                        Directory.CreateDirectory(dossier);

                    var nomFichier = Guid.NewGuid().ToString() + "_" + fichierPDF.FileName;
                    var chemin = Path.Combine(dossier, nomFichier);

                    using (var stream = new FileStream(chemin, FileMode.Create))
                        await fichierPDF.CopyToAsync(stream);

                    cours.FichierPDF = "/pdfs/" + nomFichier;
                }
            }

            ModelState.Remove("FichierPDF");
            ModelState.Remove("Enseignant");
            ModelState.Remove("CoursParcours");

            if (ModelState.IsValid)
            {
                _context.Add(cours);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(cours);
        }

        // GET: Cours/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cours = await _context.Cours.FindAsync(id);
            if (cours == null) return NotFound();

            return View(cours);
        }

        // POST: Cours/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Titre,Description,EnseignantId")] Cours cours,
            IFormFile fichierPDF)
        {
            if (id != cours.Id) return NotFound();

            var coursExistant = await _context.Cours.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
            if (coursExistant == null) return NotFound();

            // Conserver l'ancien PDF par défaut
            cours.FichierPDF = coursExistant.FichierPDF;
            // Conserver l'enseignant original
            cours.EnseignantId = coursExistant.EnseignantId;

            // ===== GESTION DU NOUVEAU PDF =====
            if (fichierPDF != null && fichierPDF.Length > 0)
            {
                if (fichierPDF.ContentType != "application/pdf")
                {
                    ModelState.AddModelError("", "Le fichier doit être un PDF.");
                }
                else
                {
                    // Supprime l'ancien fichier s'il existe
                    if (!string.IsNullOrEmpty(coursExistant.FichierPDF))
                    {
                        var ancienChemin = Path.Combine(
                            Directory.GetCurrentDirectory(), "wwwroot",
                            coursExistant.FichierPDF.TrimStart('/'));
                        if (System.IO.File.Exists(ancienChemin))
                            System.IO.File.Delete(ancienChemin);
                    }

                    var dossier = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "pdfs");
                    if (!Directory.Exists(dossier))
                        Directory.CreateDirectory(dossier);

                    var nomFichier = Guid.NewGuid().ToString() + "_" + fichierPDF.FileName;
                    var chemin = Path.Combine(dossier, nomFichier);

                    using (var stream = new FileStream(chemin, FileMode.Create))
                        await fichierPDF.CopyToAsync(stream);

                    cours.FichierPDF = "/pdfs/" + nomFichier;
                }
            }

            ModelState.Remove("FichierPDF");
            ModelState.Remove("Enseignant");
            ModelState.Remove("CoursParcours");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cours);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CoursExists(cours.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(cours);
        }

        // GET: Cours/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cours = await _context.Cours
                .Include(c => c.Enseignant)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cours == null) return NotFound();

            return View(cours);
        }

        // POST: Cours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cours = await _context.Cours.FindAsync(id);

            if (cours != null)
            {
                if (!string.IsNullOrEmpty(cours.FichierPDF))
                {
                    var chemin = Path.Combine(
                        Directory.GetCurrentDirectory(), "wwwroot",
                        cours.FichierPDF.TrimStart('/'));
                    if (System.IO.File.Exists(chemin))
                        System.IO.File.Delete(chemin);
                }
                _context.Cours.Remove(cours);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Cours/TelechargerPDF/5
        public async Task<IActionResult> TelechargerPDF(int id)
        {
            var cours = await _context.Cours.FindAsync(id);
            if (cours == null || string.IsNullOrEmpty(cours.FichierPDF))
                return NotFound();

            var cheminComplet = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot",
                cours.FichierPDF.TrimStart('/'));
            if (!System.IO.File.Exists(cheminComplet))
                return NotFound();

            var memory = new MemoryStream();
            using (var stream = new FileStream(cheminComplet, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            var nomFichier = Path.GetFileName(cours.FichierPDF);
            if (nomFichier.Contains("_"))
                nomFichier = nomFichier.Substring(nomFichier.IndexOf('_') + 1);

            return File(memory, "application/pdf", nomFichier);
        }

        private bool CoursExists(int id)
        {
            return _context.Cours.Any(e => e.Id == id);
        }
    }
}