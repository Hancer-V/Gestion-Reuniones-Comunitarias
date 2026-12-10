using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Core
{
    public abstract class BaseService<TDto, TSaveDto, TUpdateDto> : IBaseService<TDto, TSaveDto, TUpdateDto>
    {
        public abstract Task<ServiceResult<IEnumerable<TDto>>> GetAllAsync();
        public abstract Task<ServiceResult<TDto>> GetByIdAsync(int id);
        public abstract Task<ServiceResult<TDto>> SaveAsync(TSaveDto dto);
        public abstract Task<ServiceResult<TDto>> UpdateAsync(TUpdateDto dto);
        public abstract Task<ServiceResult<bool>> RemoveAsync(int id);
    }
}