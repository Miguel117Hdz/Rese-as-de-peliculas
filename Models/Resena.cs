using System.ComponentModel.DataAnnotations;

namespace Resenas.Models
{
    public enum EstadoResena
    {
        Pendiente,
        Aprobada,
        Rechazada
    }

    public class Resena
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "La película es requerida")]
        public int PeliculaId { get; set; }
        
        [Required(ErrorMessage = "El usuario es requerido")]
        [StringLength(450, ErrorMessage = "El ID de usuario no puede exceder 450 caracteres")]
        public string UsuarioId { get; set; }
        
        [Required(ErrorMessage = "El texto de la reseña es requerido")]
        [StringLength(1000, ErrorMessage = "El texto no puede exceder 1000 caracteres")]
        public string Texto { get; set; }
        
        [Required(ErrorMessage = "La puntuación es requerida")]
        [Range(1, 5, ErrorMessage = "La puntuación debe estar entre 1 y 5")]
        public int Puntuacion { get; set; }
        
        [Required(ErrorMessage = "El estado es requerido")]
        public EstadoResena Estado { get; set; }

        public Pelicula? Pelicula { get; set; }
    }
}
