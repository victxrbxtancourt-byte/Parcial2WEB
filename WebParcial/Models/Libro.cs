using System.ComponentModel.DataAnnotations;

namespace WebParcial.Models
{
    public class Libro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La librería es obligatoria")]
        public int LibreriaId { get; set; }

        public Libreria? Libreria { get; set; }

        [Required(ErrorMessage = "El tipo es obligatorio")]
        [RegularExpression("^(fisico|digital)$", ErrorMessage = "El tipo solo puede ser 'fisico' o 'digital'")]
        public string Tipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El género es obligatorio")]
        [MaxLength(100)]
        public string Genero { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(200)]
        public string Nombre { get; set; } = string.Empty;
    }
}
