using guarderia.Models.Entidades.Base;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace guarderia.Models.Entidades
{
    public class AsignacionModel : BaseModel
    {
        [Required(ErrorMessage = "La fecha de asignación es requerida")]
        public DateTime FechaAsignacion { get; set; }

        public string CodigoAsignacion { get; set; }

        // Relación con Niño
        [ForeignKey("NinoModel")]
        public int NinoModelId { get; set; }
        public NinoModel NinoModel { get; set; }

        // Relación con Cuidador
        [ForeignKey("CuidadorModel")]
        public int CuidadorModelId { get; set; }
        public CuidadorModel CuidadorModel { get; set; }

        // Relación con Pagos
        public ICollection<PagoModel> Pagos { get; set; }
    }
}

