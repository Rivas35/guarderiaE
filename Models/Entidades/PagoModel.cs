using guarderia.Models.Entidades.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace guarderia.Models.Entidades
{
    public class PagoModel : BaseModel
    {
        [Required]
        public DateTime FechaPago { get; set; }

        [Required]
        public double Monto { get; set; }

        [Required]
        [ForeignKey("AsignacionModel")]
        public int AsignacionModelId { get; set; }
        public AsignacionModel AsignacionModel { get; set; }

        [Required]
        public string MetodoPago { get; set; } // Efectivo, Tarjeta, Transferencia
    }
}
