using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public StatisticsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var dateFrom = DateTime.Now.AddDays(-28);

            var sessions = await _context.TrainingSessions
                .Include(s => s.Exercises)
                    .ThenInclude(e => e.ExerciseType)
                .Where(s => s.UserId == userId && s.StartTime >= dateFrom)
                .OrderByDescending(s => s.StartTime)
                .ToListAsync();

            var model = sessions.Select(s => new SessionStatsViewModel
            {
                SessionId = s.Id,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Description = s.Description,
                ExerciseStats = s.Exercises?
                    .GroupBy(e => e.ExerciseType)
                    .Select(g => new ExerciseStatsViewModel
                    {
                        ExerciseName = g.Key?.Name ?? "Brak nazwy",
                        TimesPerformed = g.Count(),
                        TotalReps = g.Sum(x => x.Sets * x.Reps),
                        AverageWeight = g.Average(x => x.Weight),
                        MaxWeight = g.Max(x => x.Weight)
                    })
                    .OrderByDescending(es => es.TimesPerformed)
                    .ToList() ?? new List<ExerciseStatsViewModel>()
            }).ToList();

            return View(model);
        }
    }
}
