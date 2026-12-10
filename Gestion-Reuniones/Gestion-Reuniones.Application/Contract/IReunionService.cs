using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Reunion;

namespace Gestion_Reuniones.Application.Contract
{
    public interface IReunionService : IBaseService<ReunionDto, ReunionSaveDto, ReunionUpdateDto>
    {
        // Sobrecarga para filtrar reuniones por estado (Programada, Realizada, Cancelada)
        Task<ServiceResult<IEnumerable<ReunionDto>>> GetAllAsync(string estado);
    }
}