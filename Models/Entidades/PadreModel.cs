using guarderia.Models.Entidades.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace guarderia.Models.Entidades
{
    public class PadreModel : BaseModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es requerido")]
        [StringLength(100)]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido")]
        [Phone(ErrorMessage = "Número de teléfono inválido")]
        [StringLength(20)]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100)]
        public string Email { get; set; }

        // Relación con Niño
        public ICollection<NinoModel> Ninos { get; set; } = new List<NinoModel>();

        // Nombre completo para DropDownList
        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}



