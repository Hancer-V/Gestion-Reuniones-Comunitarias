using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Asistencia;
using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Interfaces;

namespace Gestion_Reuniones.Application.Service
{
    public class AsistenciaService : BaseService<AsistenciaDto, AsistenciaSaveDto, AsistenciaUpdateDto>, IAsistenciaService
    {
        private readonly IAsistenciaRepository _asistenciaRepository;
        private readonly IReunionRepository _reunionRepository;
        private readonly IResidenteRepository _residenteRepository;

        public AsistenciaService(
            IAsistenciaRepository asistenciaRepository,
            IReunionRepository reunionRepository,
            IResidenteRepository residenteRepository)
        {
            _asistenciaRepository = asistenciaRepository;
            _reunionRepository = reunionRepository;
            _residenteRepository = residenteRepository;
        }

        private async Task<string?> ValidarCamposAsync(AsistenciaSaveDto dto, int? idActual = null)
        {
            if (dto == null)
                return "Los datos de asistencia son requeridos.";

            if (dto.ReunionId <= 0)
                return "Debe indicar un ReunionId válido.";

            if (dto.ResidenteId <= 0)
                return "Debe indicar un ResidenteId válido.";

            var reunion = await _reunionRepository.GetByIdAsync(dto.ReunionId);
            if (reunion == null)
                return $"La reunión con Id {dto.ReunionId} no existe.";

            var residente = await _residenteRepository.GetByIdAsync(dto.ResidenteId);
            if (residente == null)
                return $"El residente con Id {dto.ResidenteId} no existe.";

            if (!residente.Activo)
                return $"El residente '{residente.NombreCompleto}' se encuentra inactivo.";

            if (dto.Asistio && !dto.HoraLlegada.HasValue)
                return "Debe indicar la HoraLlegada cuando Asistio es true.";

            if (!dto.Asistio && dto.HoraLlegada.HasValue)
                return "No debe registrar HoraLlegada si Asistio es false.";

            if (dto.Observaciones.Length > 300)
                return "Las observaciones no pueden exceder los 300 caracteres.";

            var asistenciasReunion = await _asistenciaRepository.GetByReunionIdAsync(dto.ReunionId);
            if (asistenciasReunion.Any(a => a.ResidenteId == dto.ResidenteId && a.Id != idActual))
                return "Este residente ya tiene un registro de asistencia para esta reunión.";

            return null;
        }

        public override async Task<ServiceResult<IEnumerable<AsistenciaDto>>> GetAllAsync()
        {
            var items = await _asistenciaRepository.GetAllAsync();
            return ServiceResult<IEnumerable<AsistenciaDto>>.Ok(items.Select(MapToDto));
        }

        public override async Task<ServiceResult<AsistenciaDto>> GetByIdAsync(int id)
        {
            if (id <= 0) return ServiceResult<AsistenciaDto>.Fail("El Id debe ser mayor a 0.");

            var entity = await _asistenciaRepository.GetByIdAsync(id);
            if (entity == null) return ServiceResult<AsistenciaDto>.Fail($"No se encontró la asistencia con Id {id}.");

            return ServiceResult<AsistenciaDto>.Ok(MapToDto(entity));
        }

        public async Task<ServiceResult<IEnumerable<AsistenciaDto>>> GetByReunionIdAsync(int reunionId)
        {
            if (reunionId <= 0) return ServiceResult<IEnumerable<AsistenciaDto>>.Fail("El ReunionId debe ser mayor a 0.");

            var items = await _asistenciaRepository.GetByReunionIdAsync(reunionId);
            return ServiceResult<IEnumerable<AsistenciaDto>>.Ok(items.Select(MapToDto));
        }

        public override async Task<ServiceResult<AsistenciaDto>> SaveAsync(AsistenciaSaveDto dto)
        {
            var error = await ValidarCamposAsync(dto);
            if (error != null) return ServiceResult<AsistenciaDto>.Fail(error);

            var entity = new Asistencia
            {
                ReunionId = dto.ReunionId,
                ResidenteId = dto.ResidenteId,
                Asistio = dto.Asistio,
                HoraLlegada = dto.HoraLlegada,
                Observaciones = dto.Observaciones.Trim()
            };

            await _asistenciaRepository.AddAsync(entity);
            return ServiceResult<AsistenciaDto>.Ok(MapToDto(entity), "Asistencia registrada correctamente.");
        }

        public override async Task<ServiceResult<AsistenciaDto>> UpdateAsync(AsistenciaUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return ServiceResult<AsistenciaDto>.Fail("El Id de la asistencia debe ser mayor a 0.");

            var existing = await _asistenciaRepository.GetByIdAsync(dto.Id);
            if (existing == null) return ServiceResult<AsistenciaDto>.Fail($"No se encontró la asistencia con Id {dto.Id}.");

            var error = await ValidarCamposAsync(dto, dto.Id);
            if (error != null) return ServiceResult<AsistenciaDto>.Fail(error);

            existing.ReunionId = dto.ReunionId;
            existing.ResidenteId = dto.ResidenteId;
            existing.Asistio = dto.Asistio;
            existing.HoraLlegada = dto.HoraLlegada;
            existing.Observaciones = dto.Observaciones.Trim();

            await _asistenciaRepository.UpdateAsync(existing);
            return ServiceResult<AsistenciaDto>.Ok(MapToDto(existing), "Asistencia actualizada correctamente.");
        }

        public override async Task<ServiceResult<bool>> RemoveAsync(int id)
        {
            if (id <= 0) return ServiceResult<bool>.Fail("El Id debe ser mayor a 0.");

            var existing = await _asistenciaRepository.GetByIdAsync(id);
            if (existing == null) return ServiceResult<bool>.Fail($"No se encontró la asistencia con Id {id}.");

            await _asistenciaRepository.DeleteAsync(id);
            return ServiceResult<bool>.Ok(true, "Asistencia eliminada correctamente.");
        }

        private static AsistenciaDto MapToDto(Asistencia a) => new()
        {
            Id = a.Id,
            ReunionId = a.ReunionId,
            ResidenteId = a.ResidenteId,
            Asistio = a.Asistio,
            HoraLlegada = a.HoraLlegada,
            Observaciones = a.Observaciones
        };
    }
}