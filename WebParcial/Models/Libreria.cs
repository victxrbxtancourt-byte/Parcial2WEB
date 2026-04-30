using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebParcial.Models
{
    public class Libreria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [MaxLength(250)]
        public string Direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [MaxLength(100)]
        public string Ciudad { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}
