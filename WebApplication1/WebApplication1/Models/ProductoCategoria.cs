using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ProductoCategoria
    {
        public int PrcId { get; set; }
        public int ProId { get; set; }
        public int CatId { get; set; }

        [Display(Name = "Activo")]
        public bool PrcActivo { get; set; }

        [Display(Name = "Fecha de Asignación")]
        public DateTime PrcFechaAsignacion { get; set; }

        // Propiedad adicional para formato de fecha en JSON
        public string PrcFechaAsignacionFormato
        {
            get { return PrcFechaAsignacion.ToString("dd/MM/yyyy"); }
        }

        // Datos relacionados
        public string ProNombre { get; set; }
        public string CatNombre { get; set; }
    }
}