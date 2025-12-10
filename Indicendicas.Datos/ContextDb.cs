using Incidencias.Model;
using Microsoft.EntityFrameworkCore;

namespace Incidencias.Datos
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions<ContextDb> options) : base(options)
        {
            
        }

        public DbSet<IncidentesModel> Incidentes { get; set; }
    }
}
