using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Core
{
    public interface IBaseService<TDto, TSaveDto, TUpdateDto>
    {
        Task<ServiceResult<IEnumerable<TDto>>> GetAllAsync();
        Task<ServiceResult<TDto>> GetByIdAsync(int id);
        Task<ServiceResult<TDto>> SaveAsync(TSaveDto dto);
        Task<ServiceResult<TDto>> UpdateAsync(TUpdateDto dto);
        Task<ServiceResult<bool>> RemoveAsync(int id);
    }
}