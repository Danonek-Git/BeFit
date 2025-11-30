namespace WebApplication1.Models
{
    public class SessionStatsViewModel
    {
        public int SessionId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Description { get; set; }
        public List<ExerciseStatsViewModel> ExerciseStats { get; set; } = new();
    }
}
