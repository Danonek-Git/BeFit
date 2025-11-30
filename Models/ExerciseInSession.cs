using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ExerciseInSession
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }

        public TrainingSession? TrainingSession { get; set; }

        [Required]
        [Display(Name = "Rodzaj ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        public ExerciseType? ExerciseType { get; set; }

        [Required(ErrorMessage = "Podaj użyte obciążenie.")]
        [Range(0, 1000, ErrorMessage = "Obciążenie musi być w zakresie od 0 do 1000 kg.")]
        [Display(Name = "Obciążenie [kg]")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "Podaj liczbę serii.")]
        [Range(1, 50, ErrorMessage = "Liczba serii musi być w zakresie od 1 do 50.")]
        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Required(ErrorMessage = "Podaj liczbę powtórzeń.")]
        [Range(1, 200, ErrorMessage = "Liczba powtórzeń musi być w zakresie od 1 do 200.")]
        [Display(Name = "Liczba powtórzeń w serii")]
        public int Reps { get; set; }

        [Display(Name = "Łączna liczba powtórzeń")]
        public int TotalReps => Sets * Reps;
    }
}
