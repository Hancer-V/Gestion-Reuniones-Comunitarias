using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Acuerdo;
using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Interfaces;

namespace Gestion_Reuniones.Application.Service
{
    public class AcuerdoService : BaseService<AcuerdoDto, AcuerdoSaveDto, AcuerdoUpdateDto>, IAcuerdoService
    {
        private readonly IAcuerdoRepository _acuerdoRepository;
        private readonly IReunionRepository _reunionRepository;
        private readonly IResidenteRepository _residenteRepository;
        private static readonly string[] EstadosValidos = { "Pendiente", "EnProgreso", "Cumplido" };

        public AcuerdoService(
            IAcuerdoRepository acuerdoRepository,
            IReunionRepository reunionRepository,
            IResidenteRepository residenteRepository)
        {
            _acuerdoRepository = acuerdoRepository;
            _reunionRepository = reunionRepository;
            _residenteRepository = residenteRepository;
        }

        private async Task<string?> ValidarCamposAsync(AcuerdoSaveDto dto)
        {
            if (dto == null)
                return "Los datos del acuerdo son requeridos.";

            if (dto.ReunionId <= 0)
                return "Debe indicar un ReunionId válido.";

            var reunion = await _reunionRepository.GetByIdAsync(dto.ReunionId);
            if (reunion == null)
                return $"La reunión con Id {dto.ReunionId} no existe.";

            if (dto.ResidenteResponsableId.HasValue)
            {
                if (dto.ResidenteResponsableId.Value <= 0)
                    return "El ResidenteResponsableId debe ser mayor a 0.";

                var residente = await _residenteRepository.GetByIdAsync(dto.ResidenteResponsableId.Value);
                if (residente == null)
                    return $"El residente responsable con Id {dto.ResidenteResponsableId.Value} no existe.";
            }

            if (string.IsNullOrWhiteSpace(dto.Titulo) || dto.Titulo.Trim().Length < 5)
                return "El título del acuerdo es obligatorio y debe tener al menos 5 caracteres.";

            if (string.IsNullOrWhiteSpace(dto.Descripcion))
                return "La descripción del acuerdo es obligatoria.";

            if (dto.FechaLimite == default)
                return "La fecha límite del acuerdo es obligatoria.";

            if (dto.FechaLimite.Date < reunion.FechaHora.Date)
                return "La fecha límite no puede ser anterior a la fecha de la reunión.";

            if (!EstadosValidos.Contains(dto.EstadoSeguimiento))
                return $"El estado '{dto.EstadoSeguimiento}' no es válido. Use: Pendiente, EnProgreso o Cumplido.";

            return null;
        }

        public override async Task<ServiceResult<IEnumerable<AcuerdoDto>>> GetAllAsync()
        {
            var items = await _acuerdoRepository.GetAllAsync();
            return ServiceResult<IEnumerable<AcuerdoDto>>.Ok(items.Select(MapToDto));
        }

        public override async Task<ServiceResult<AcuerdoDto>> GetByIdAsync(int id)
        {
            if (id <= 0) return ServiceResult<AcuerdoDto>.Fail("El Id debe ser mayor a 0.");

            var entity = await _acuerdoRepository.GetByIdAsync(id);
            if (entity == null) return ServiceResult<AcuerdoDto>.Fail($"No se encontró el acuerdo con Id {id}.");

            return ServiceResult<AcuerdoDto>.Ok(MapToDto(entity));
        }

        public async Task<ServiceResult<IEnumerable<AcuerdoDto>>> GetByReunionIdAsync(int reunionId)
        {
            if (reunionId <= 0) return ServiceResult<IEnumerable<AcuerdoDto>>.Fail("El ReunionId debe ser mayor a 0.");

            var items = await _acuerdoRepository.GetByReunionIdAsync(reunionId);
            return ServiceResult<IEnumerable<AcuerdoDto>>.Ok(items.Select(MapToDto));
        }

        public override async Task<ServiceResult<AcuerdoDto>> SaveAsync(AcuerdoSaveDto dto)
        {
            var error = await ValidarCamposAsync(dto);
            if (error != null) return ServiceResult<AcuerdoDto>.Fail(error);

            var entity = new Acuerdo
            {
                ReunionId = dto.ReunionId,
                ResidenteResponsableId = dto.ResidenteResponsableId,
                Titulo = dto.Titulo.Trim(),
                Descripcion = dto.Descripcion.Trim(),
                FechaLimite = dto.FechaLimite,
                EstadoSeguimiento = dto.EstadoSeguimiento
            };

            await _acuerdoRepository.AddAsync(entity);
            return ServiceResult<AcuerdoDto>.Ok(MapToDto(entity), "Acuerdo registrado correctamente.");
        }

        public override async Task<ServiceResult<AcuerdoDto>> UpdateAsync(AcuerdoUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return ServiceResult<AcuerdoDto>.Fail("El Id del acuerdo debe ser mayor a 0.");

            var existing = await _acuerdoRepository.GetByIdAsync(dto.Id);
            if (existing == null) return ServiceResult<AcuerdoDto>.Fail($"No se encontró el acuerdo con Id {dto.Id}.");

            var error = await ValidarCamposAsync(dto);
            if (error != null) return ServiceResult<AcuerdoDto>.Fail(error);

            existing.ReunionId = dto.ReunionId;
            existing.ResidenteResponsableId = dto.ResidenteResponsableId;
            existing.Titulo = dto.Titulo.Trim();
            existing.Descripcion = dto.Descripcion.Trim();
            existing.FechaLimite = dto.FechaLimite;
            existing.EstadoSeguimiento = dto.EstadoSeguimiento;

            await _acuerdoRepository.UpdateAsync(existing);
            return ServiceResult<AcuerdoDto>.Ok(MapToDto(existing), "Acuerdo actualizado correctamente.");
        }

        public override async Task<ServiceResult<bool>> RemoveAsync(int id)
        {
            if (id <= 0) return ServiceResult<bool>.Fail("El Id debe ser mayor a 0.");

            var existing = await _acuerdoRepository.GetByIdAsync(id);
            if (existing == null) return ServiceResult<bool>.Fail($"No se encontró el acuerdo con Id {id}.");

            await _acuerdoRepository.DeleteAsync(id);
            return ServiceResult<bool>.Ok(true, "Acuerdo eliminado correctamente.");
        }

        private static AcuerdoDto MapToDto(Acuerdo a) => new()
        {
            Id = a.Id,
            ReunionId = a.ReunionId,
            ResidenteResponsableId = a.ResidenteResponsableId,
            Titulo = a.Titulo,
            Descripcion = a.Descripcion,
            FechaLimite = a.FechaLimite,
            EstadoSeguimiento = a.EstadoSeguimiento
        };
    }
}