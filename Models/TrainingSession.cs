using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Użytkownik")]
        public IdentityUser? User { get; set; }

        [Required(ErrorMessage = "Data i czas rozpoczęcia są wymagane.")]
        [Display(Name = "Rozpoczęcie sesji")]
        [DataType(DataType.DateTime)]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Data i czas zakończenia są wymagane.")]
        [Display(Name = "Zakończenie sesji")]
        [DataType(DataType.DateTime)]
        public DateTime EndTime { get; set; }

        [Display(Name = "Opis sesji")]
        [StringLength(200, ErrorMessage = "Opis może mieć maksymalnie 200 znaków.")]
        public string? Description { get; set; }

        public ICollection<ExerciseInSession>? Exercises { get; set; }
    }
}
