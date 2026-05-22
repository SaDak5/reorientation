using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reorientationn.Models;
using System.Linq;

namespace Reorientationn.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CODE_ENSEIGNANT = "reorientation2026";

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ─── LOGIN GET ────────────────────────────────────────────
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserRole") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // ─── LOGIN POST ───────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string motDePasse)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(motDePasse))
            {
                ViewBag.Erreur = "Email et mot de passe sont obligatoires.";
                return View();
            }

            var user = _context.Utilisateurs
                .FirstOrDefault(u => u.Email == email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(motDePasse, user.MotDePasse))
            {
                ViewBag.Erreur = "Email ou mot de passe incorrect.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());
            HttpContext.Session.SetString("UserNom", user.Nom + " " + user.Prenom);

            return RedirectToAction("Index", "Home");
        }

        // ─── REGISTER GET ─────────────────────────────────────────
        [HttpGet]
        public IActionResult Register() => View(new SignUpViewModel());

        // ─── REGISTER POST ────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(SignUpViewModel model)
        {
            
            if (_context.Utilisateurs.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
            }

            // Vérifier code enseignant (seulement si le rôle est Enseignant)
            if (model.Role == "Enseignant" && model.CodeEnseignant != CODE_ENSEIGNANT)
            {
                ModelState.AddModelError("CodeEnseignant", "Code enseignant incorrect.");
            }

            // Vérifier type bac si étudiant
            if (model.Role == "Etudiant" && string.IsNullOrEmpty(model.TypeBac))
            {
                ModelState.AddModelError("TypeBac", "Veuillez choisir votre type de Bac.");
            }

            // Supprimer les champs de validation qui ne sont pas nécessaires
            ModelState.Remove("CodeEnseignant");
            ModelState.Remove("TypeBac");
            ModelState.Remove("Note_Maths");
            ModelState.Remove("Note_Physique");
            ModelState.Remove("Note_Informatique");
            ModelState.Remove("Note_Anglais");
            ModelState.Remove("Note_Francais");
            ModelState.Remove("Note_Arabe");
            ModelState.Remove("Note_SVT");
            ModelState.Remove("Note_Chimie");
            ModelState.Remove("Note_Economie");
            ModelState.Remove("Note_Gestion");
            ModelState.Remove("Note_Philosophie");
            ModelState.Remove("Note_HistoireGeo");
            ModelState.Remove("Note_Sport");
            ModelState.Remove("Note_Specialite");

            if (!ModelState.IsValid)
                return View(model);

            // Crypter le mot de passe
            string motDePasseCrypte = BCrypt.Net.BCrypt.HashPassword(model.MotDePasse);

            // ─── CAS ENSEIGNANT ─────────────────────────────────────
            if (model.Role == "Enseignant")
            {
                var enseignant = new Enseignant
                {
                    Nom = model.Nom,
                    Prenom = model.Prenom,
                    Email = model.Email,
                    MotDePasse = motDePasseCrypte,
                    Specialite = model.Specialite
                };

                _context.Enseignants.Add(enseignant);
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", enseignant.Id);
                HttpContext.Session.SetString("UserRole", "Enseignant");
                HttpContext.Session.SetString("UserNom",
                    enseignant.Nom + " " + enseignant.Prenom);

                return RedirectToAction("Index", "Home");
            }
            // ─── CAS ETUDIANT ───────────────────────────────────────
            else // Etudiant
            {
                var etudiant = new Etudiant
                {
                    Nom = model.Nom,
                    Prenom = model.Prenom,
                    Email = model.Email,
                    MotDePasse = motDePasseCrypte,
                    Section = model.TypeBac
                };
                _context.Etudiants.Add(etudiant);
                await _context.SaveChangesAsync();

                // Enregistrer les notes et calculer le FG
                float totalPondere = 0;
                float totalCoefficients = 0;

                if (!string.IsNullOrEmpty(model.TypeBac) &&
                    BacHelper.MatiereParBac.ContainsKey(model.TypeBac))
                {
                    foreach (var mat in BacHelper.MatiereParBac[model.TypeBac])
                    {
                        float? note = BacHelper.GetNote(mat.Champ, model);
                        if (note.HasValue)
                        {
                            _context.NoteMatieres.Add(new NoteMatiere
                            {
                                NomMatiere = mat.Nom,
                                Note = note.Value,
                                Coefficient = mat.Coefficient,
                                EtudiantId = etudiant.Id
                            });

                            totalPondere += note.Value * mat.Coefficient;
                            totalCoefficients += mat.Coefficient;
                        }
                    }
                    await _context.SaveChangesAsync();

                    // Calculer et sauvegarder le FG
                    etudiant.FG = totalCoefficients > 0 ? totalPondere / totalCoefficients : 0;
                    _context.Etudiants.Update(etudiant);
                    await _context.SaveChangesAsync();
                }

                HttpContext.Session.SetInt32("UserId", etudiant.Id);
                HttpContext.Session.SetString("UserRole", "Etudiant");
                HttpContext.Session.SetString("UserNom",
                    etudiant.Nom + " " + etudiant.Prenom);

                return RedirectToAction("Index", "Home");
            }
        }

        // ─── LOGOUT ───────────────────────────────────────────────
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}