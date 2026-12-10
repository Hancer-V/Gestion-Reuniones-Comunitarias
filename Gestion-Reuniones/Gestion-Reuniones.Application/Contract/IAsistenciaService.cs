using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Asistencia;

namespace Gestion_Reuniones.Application.Contract
{
    public interface IAsistenciaService : IBaseService<AsistenciaDto, AsistenciaSaveDto, AsistenciaUpdateDto>
    {
        Task<ServiceResult<IEnumerable<AsistenciaDto>>> GetByReunionIdAsync(int reunionId);
    }
}