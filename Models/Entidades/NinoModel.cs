using guarderia.Models.Entidades.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace guarderia.Models.Entidades
{
    public class NinoModel : BaseModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es requerido")]
        [StringLength(100)]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
        [DataType(DataType.Date)]
        public DateTime Fecha_Nacimiento { get; set; }

        public string Alergias { get; set; }

        [Display(Name = "Padre")]
        public int? PadreModelId { get; set; }  // OPCIONAL

        [ForeignKey("PadreModelId")]
        public PadreModel? PadreModel { get; set; }

        public bool isDelete { get; set; } = false;
    }
}






