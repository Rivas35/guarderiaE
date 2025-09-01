using Microsoft.EntityFrameworkCore;
using guarderia.Models.Entidades;

namespace guarderia.Data
{
    public class DatosDbContext : DbContext
    {
        public DatosDbContext(DbContextOptions op) : base(op) { }

        public DbSet<CuidadorModel> Cuidadores { get; set; }
        public DbSet<NinoModel> Ninos { get; set; }
        public DbSet<PadreModel> Padres { get; set; }
        public DbSet<AsignacionModel> Asignaciones { get; set; }
        public DbSet<CuidadorAsignadoModel> CuidadoresAsignados { get; set; }
        public DbSet<PagoModel> Pagos { get; set; }
    }
}



