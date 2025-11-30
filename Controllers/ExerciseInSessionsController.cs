using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ExerciseInSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ExerciseInSessionsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: ExerciseInSessions
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var exercises = _context.ExercisesInSessions
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .Where(e => e.TrainingSession.UserId == userId);

            return View(await exercises.ToListAsync());
        }

        // GET: ExerciseInSessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exerciseInSession = await _context.ExercisesInSessions
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exerciseInSession == null)
            {
                return NotFound();
            }
            if (exerciseInSession.TrainingSession.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            return View(exerciseInSession);
        }

        // GET: ExerciseInSessions/Create
        public IActionResult Create(int? trainingSessionId)
        {
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            var userId = _userManager.GetUserId(User);
            var sessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToList();

            ViewData["TrainingSessionId"] = new SelectList(sessions, "Id", "StartTime", trainingSessionId);

            return View();
        }

        // POST: ExerciseInSessions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] ExerciseInSession exerciseInSession)
        {
            var userId = _userManager.GetUserId(User);

            var session = await _context.TrainingSessions.FirstOrDefaultAsync(s => s.Id == exerciseInSession.TrainingSessionId && s.UserId == userId);

            if (session == null)
            {
                return Forbid();
            }


            if (ModelState.IsValid)
            {
                _context.Add(exerciseInSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exerciseInSession.ExerciseTypeId);
            var sessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToList();

            ViewData["TrainingSessionId"] = new SelectList(sessions, "Id", "StartTime");

            return View(exerciseInSession);
        }

        // GET: ExerciseInSessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var exerciseInSession = await _context.ExercisesInSessions
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exerciseInSession == null)
            {
                return NotFound();
            }

            if (exerciseInSession.TrainingSession.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exerciseInSession.ExerciseTypeId);
            var userId = _userManager.GetUserId(User);
            var sessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToList();

            ViewData["TrainingSessionId"] = new SelectList(sessions, "Id", "StartTime");

            return View(exerciseInSession);
        }

        // POST: ExerciseInSessions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] ExerciseInSession exerciseInSession)
        {
            if (id != exerciseInSession.Id)
            {
                return NotFound();
            }
            var userId = _userManager.GetUserId(User);
            var session = await _context.TrainingSessions.FirstOrDefaultAsync(s => s.Id == exerciseInSession.TrainingSessionId && s.UserId == userId);

            if (session == null)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exerciseInSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExerciseInSessionExists(exerciseInSession.Id))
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
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exerciseInSession.ExerciseTypeId);
            var sessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToList();

            ViewData["TrainingSessionId"] = new SelectList(sessions, "Id", "StartTime");

            return View(exerciseInSession);
        }

        // GET: ExerciseInSessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exerciseInSession = await _context.ExercisesInSessions
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exerciseInSession == null)
            {
                return NotFound();
            }

            return View(exerciseInSession);
        }

        // POST: ExerciseInSessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exerciseInSession = await _context.ExercisesInSessions.Include(e => e.TrainingSession).FirstOrDefaultAsync(e => e.Id == id);

            if (exerciseInSession == null)
            {
                return NotFound();
            }

            if (exerciseInSession.TrainingSession.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            _context.ExercisesInSessions.Remove(exerciseInSession);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExerciseInSessionExists(int id)
        {
            return _context.ExercisesInSessions.Any(e => e.Id == id);
        }
    }
}
