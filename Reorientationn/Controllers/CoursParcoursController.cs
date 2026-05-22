using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Reorientationn.Models;

namespace Reorientationn.Controllers
{
    public class CoursParcoursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursParcoursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CoursParcours
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CoursParcours.Include(c => c.Cours).Include(c => c.Parcours);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: CoursParcours/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coursParcours = await _context.CoursParcours
                .Include(c => c.Cours)
                .Include(c => c.Parcours)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (coursParcours == null)
            {
                return NotFound();
            }

            return View(coursParcours);
        }

        // GET: CoursParcours/Create
        public IActionResult Create()
        {
            ViewData["CoursId"] = new SelectList(_context.Cours, "Id", "Id");
            ViewData["ParcoursId"] = new SelectList(_context.Parcours, "Id", "Id");
            return View();
        }

        // POST: CoursParcours/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CoursId,ParcoursId")] CoursParcours coursParcours)
        {
            if (ModelState.IsValid)
            {
                _context.Add(coursParcours);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CoursId"] = new SelectList(_context.Cours, "Id", "Id", coursParcours.CoursId);
            ViewData["ParcoursId"] = new SelectList(_context.Parcours, "Id", "Id", coursParcours.ParcoursId);
            return View(coursParcours);
        }

        // GET: CoursParcours/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coursParcours = await _context.CoursParcours.FindAsync(id);
            if (coursParcours == null)
            {
                return NotFound();
            }
            ViewData["CoursId"] = new SelectList(_context.Cours, "Id", "Id", coursParcours.CoursId);
            ViewData["ParcoursId"] = new SelectList(_context.Parcours, "Id", "Id", coursParcours.ParcoursId);
            return View(coursParcours);
        }

        // POST: CoursParcours/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CoursId,ParcoursId")] CoursParcours coursParcours)
        {
            if (id != coursParcours.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(coursParcours);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CoursParcoursExists(coursParcours.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CoursId"] = new SelectList(_context.Cours, "Id", "Id", coursParcours.CoursId);
            ViewData["ParcoursId"] = new SelectList(_context.Parcours, "Id", "Id", coursParcours.ParcoursId);
            return View(coursParcours);
        }

        // GET: CoursParcours/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coursParcours = await _context.CoursParcours
                .Include(c => c.Cours)
                .Include(c => c.Parcours)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (coursParcours == null)
            {
                return NotFound();
            }

            return View(coursParcours);
        }

        // POST: CoursParcours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var coursParcours = await _context.CoursParcours.FindAsync(id);
            if (coursParcours != null)
            {
                _context.CoursParcours.Remove(coursParcours);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CoursParcoursExists(int id)
        {
            return _context.CoursParcours.Any(e => e.Id == id);
        }
    }
}
