using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Categoria
    {
        public int CatId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string CatNombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(255)]
        [Display(Name = "Descripción")]
        public string CatDescripcion { get; set; }

        [Display(Name = "Activa")]
        public bool CatActiva { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime CatFechaCreacion { get; set; }

        // Propiedad adicional para formato de fecha en JSON
        public string CatFechaCreacionFormato
        {
            get { return CatFechaCreacion.ToString("dd/MM/yyyy"); }
        }
    }
}