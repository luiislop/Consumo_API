using System.ComponentModel.DataAnnotations;

namespace LopezLuisQuiz.Models
{
    public class Cliente
    {
        [Key]
        public string? Nombre { get; set; }
        
        public string? Ciudad { get; set; }

        public DateTime? FechaNac { get; set; }

        public string? Cedula  { get; set; }

    }
}
