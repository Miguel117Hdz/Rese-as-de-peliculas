using System.ComponentModel.DataAnnotations;

namespace Resenas.Models
{
    public class Reporte
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "La reseña es requerida")]
        public int ResenaId { get; set; }
        
        [Required(ErrorMessage = "El motivo del reporte es requerido")]
        [StringLength(500, ErrorMessage = "El motivo no puede exceder 500 caracteres")]
        public string Motivo { get; set; }
        
        [DataType(DataType.DateTime)]
        public DateTime FechaReporte { get; set; } = DateTime.Now;

        public Resena? Resena { get; set; }
    }
}
