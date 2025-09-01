using guarderia.Models.Entidades.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace guarderia.Models.Entidades
{
    [Table("Cuidador")]
    public class CuidadorModel : BaseModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La especialidad es requerida")]
        public string Especialidad { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El email es requerido")]
        public string Email { get; set; }

        // Relación con Asignaciones
        public ICollection<AsignacionModel> Asignaciones { get; set; }
    }
}

