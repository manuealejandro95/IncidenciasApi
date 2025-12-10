using Incidencias.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Incidencias.Datos.Incidentes
{
    public interface IIncidenteQuery
    {
        Task<IncidentesModel> AddAsync(IncidentesModel incident);
        Task<IncidentesModel?> GetByIdAsync(Guid id);
        Task<IEnumerable<IncidentesModel>> GetAllAsync();
        Task UpdateAsync(IncidentesModel incident);
        Task DeleteAsync(IncidentesModel incident); // Re
    }
}
