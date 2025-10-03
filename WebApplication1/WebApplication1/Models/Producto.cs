using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Producto
    {
        public int ProId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string ProNombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(255)]
        [Display(Name = "Descripción")]
        public string ProDescripcion { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        [Display(Name = "Precio")]
        public decimal ProPrecio { get; set; }

        [Display(Name = "Stock")]
        public int ProStock { get; set; }

        [Display(Name = "Activo")]
        public bool ProActivo { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime ProFechaCreacion { get; set; }

        // Propiedad adicional para formato de fecha en JSON
        public string ProFechaCreacionFormato
        {
            get { return ProFechaCreacion.ToString("dd/MM/yyyy"); }
        }

        // Para mostrar las categorías asociadas
        public List<Categoria> Categorias { get; set; } = new List<Categoria>();
    }
}
