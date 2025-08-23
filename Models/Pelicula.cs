using System.ComponentModel.DataAnnotations;

namespace Resenas.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(100, ErrorMessage = "El título no puede exceder 100 caracteres")]
        public string Titulo { get; set; }
        
        [Required(ErrorMessage = "La categoría es requerida")]
        public int CategoriaId { get; set; }
        
        public Categoria? Categoria { get; set; }
        public ICollection<Resena>? Resenas { get; set; }
    }
}
