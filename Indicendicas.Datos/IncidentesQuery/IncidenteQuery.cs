using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Incidencias.Datos.Incidentes;
using Incidencias.Model;
using Microsoft.EntityFrameworkCore;

namespace Incidencias.Datos.Incidentes
{
    public class IncidenteQuery : IIncidenteQuery
    {
        private readonly ContextDb _context;
        public IncidenteQuery(ContextDb context)
        {
            _context = context;
        }

        public async Task<IncidentesModel> AddAsync(IncidentesModel incident)
        {
            await _context.Incidentes.AddAsync(incident);
            await _context.SaveChangesAsync();
            return incident;
        }

        public async Task<IncidentesModel?> GetByIdAsync(Guid id)
        {
            return await _context.Incidentes.FindAsync(id);
        }

        public async Task<IEnumerable<IncidentesModel>> GetAllAsync()
        {
            return await _context.Incidentes.AsNoTracking().ToListAsync();
        }

        public async Task UpdateAsync(IncidentesModel incident)
        {
            _context.Incidentes.Update(incident);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(IncidentesModel incident)
        {
            _context.Incidentes.Remove(incident);
            await _context.SaveChangesAsync();
        }
    }
}
