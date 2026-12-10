using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Residente;

namespace Gestion_Reuniones.Application.Contract
{
    public interface IResidenteService : IBaseService<ResidenteDto, ResidenteSaveDto, ResidenteUpdateDto>
    {
        // Sobrecarga para filtrar por residentes activos o todos
        Task<ServiceResult<IEnumerable<ResidenteDto>>> GetAllAsync(bool soloActivos);
    }
}