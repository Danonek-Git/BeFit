using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<ExerciseType> ExerciseTypes { get; set; } = default!;
        public DbSet<TrainingSession> TrainingSessions { get; set; } = default!;
        public DbSet<ExerciseInSession> ExercisesInSessions { get; set; } = default!;
    }
}
