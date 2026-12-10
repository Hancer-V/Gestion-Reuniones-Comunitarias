using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Acuerdo;

namespace Gestion_Reuniones.Application.Contract
{
    public interface IAcuerdoService : IBaseService<AcuerdoDto, AcuerdoSaveDto, AcuerdoUpdateDto>
    {
        Task<ServiceResult<IEnumerable<AcuerdoDto>>> GetByReunionIdAsync(int reunionId);
    }
}