using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Nazwa ćwiczenia musi mieć od 2 do 100 znaków.")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500,
            ErrorMessage = "Opis może mieć maksymalnie 500 znaków.")]
        [Display(Name = "Opis ćwiczenia")]
        public string? Description { get; set; }

        public ICollection<ExerciseInSession>? Exercises { get; set; }
    }
}
