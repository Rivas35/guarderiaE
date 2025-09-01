using guarderia.Models.Entidades.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace guarderia.Models.Entidades
{
    public class CuidadorAsignadoModel : BaseModel
    {
        [Required]
        public string Nombre { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        public double Monto { get; set; }

        public bool isDelete { get; set; } = false;

        [Required]
        public int Dias { get; set; }

        [Required]
        public double Precio { get; set; }

        [Required]
        public double Subtotal { get; set; }

        [ForeignKey("AsignacionModel")]
        public int AsignacionModelId { get; set; }
        public AsignacionModel AsignacionModel { get; set; }

        [ForeignKey("CuidadorModel")]
        public int CuidadorModelId { get; set; }
        public CuidadorModel CuidadorModel { get; set; }
    }
}

