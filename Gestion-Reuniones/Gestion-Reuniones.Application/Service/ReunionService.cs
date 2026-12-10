using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Reunion;
using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Interfaces;

namespace Gestion_Reuniones.Application.Service
{
    public class ReunionService : BaseService<ReunionDto, ReunionSaveDto, ReunionUpdateDto>, IReunionService
    {
        private readonly IReunionRepository _repository;
        private static readonly string[] EstadosValidos = { "Programada", "Realizada", "Cancelada" };

        public ReunionService(IReunionRepository repository) => _repository = repository;

        private static string? ValidarCampos(ReunionSaveDto dto, bool esCreacion)
        {
            if (dto == null)
                return "Los datos de la reunión son requeridos.";

            if (string.IsNullOrWhiteSpace(dto.Titulo) || dto.Titulo.Trim().Length < 5)
                return "El título de la reunión es obligatorio y debe tener al menos 5 caracteres.";

            if (dto.Titulo.Length > 150)
                return "El título no puede exceder los 150 caracteres.";

            if (string.IsNullOrWhiteSpace(dto.Descripcion))
                return "La descripción o agenda de la reunión es obligatoria.";

            if (dto.FechaHora == default)
                return "La fecha y hora de la reunión son obligatorias.";

            if (esCreacion && dto.FechaHora < DateTime.UtcNow.AddMinutes(-5))
                return "La fecha y hora de una nueva reunión no puede estar en el pasado.";

            if (string.IsNullOrWhiteSpace(dto.Lugar) || dto.Lugar.Trim().Length < 3)
                return "El lugar de la reunión es obligatorio y debe tener al menos 3 caracteres.";

            if (!EstadosValidos.Contains(dto.Estado))
                return $"El estado '{dto.Estado}' no es válido. Use: Programada, Realizada o Cancelada.";

            return null;
        }

        public override async Task<ServiceResult<IEnumerable<ReunionDto>>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return ServiceResult<IEnumerable<ReunionDto>>.Ok(items.Select(MapToDto));
        }

        public async Task<ServiceResult<IEnumerable<ReunionDto>>> GetAllAsync(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return await GetAllAsync();

            var items = await _repository.GetAllAsync();
            var filtradas = items.Where(r => r.Estado.Equals(estado.Trim(), StringComparison.OrdinalIgnoreCase));
            return ServiceResult<IEnumerable<ReunionDto>>.Ok(filtradas.Select(MapToDto));
        }

        public override async Task<ServiceResult<ReunionDto>> GetByIdAsync(int id)
        {
            if (id <= 0) return ServiceResult<ReunionDto>.Fail("El Id debe ser mayor a 0.");

            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return ServiceResult<ReunionDto>.Fail($"No se encontró la reunión con Id {id}.");

            return ServiceResult<ReunionDto>.Ok(MapToDto(entity));
        }

        public override async Task<ServiceResult<ReunionDto>> SaveAsync(ReunionSaveDto dto)
        {
            var error = ValidarCampos(dto, esCreacion: true);
            if (error != null) return ServiceResult<ReunionDto>.Fail(error);

            var entity = new Reunion(
             dto.Titulo.Trim(),
             dto.Descripcion.Trim(),
             dto.FechaHora,
             dto.Lugar.Trim(),
             dto.Estado
            );

            await _repository.AddAsync(entity);
            return ServiceResult<ReunionDto>.Ok(MapToDto(entity), "Reunión creada correctamente.");
        }

        public override async Task<ServiceResult<ReunionDto>> UpdateAsync(ReunionUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return ServiceResult<ReunionDto>.Fail("El Id de la reunión debe ser mayor a 0.");

            var error = ValidarCampos(dto, esCreacion: false);
            if (error != null) return ServiceResult<ReunionDto>.Fail(error);

            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) return ServiceResult<ReunionDto>.Fail($"No se encontró la reunión con Id {dto.Id}.");

            existing.Titulo = dto.Titulo.Trim();
            existing.Descripcion = dto.Descripcion.Trim();
            existing.FechaHora = dto.FechaHora;
            existing.Lugar = dto.Lugar.Trim();
            existing.Estado = dto.Estado;

            await _repository.UpdateAsync(existing);
            return ServiceResult<ReunionDto>.Ok(MapToDto(existing), "Reunión actualizada correctamente.");
        }

        public override async Task<ServiceResult<bool>> RemoveAsync(int id)
        {
            if (id <= 0) return ServiceResult<bool>.Fail("El Id debe ser mayor a 0.");

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return ServiceResult<bool>.Fail($"No se encontró la reunión con Id {id}.");

            await _repository.DeleteAsync(id);
            return ServiceResult<bool>.Ok(true, "Reunión eliminada correctamente.");
        }

        private static ReunionDto MapToDto(Reunion r) => new()
        {
            Id = r.Id,
            Titulo = r.Titulo,
            Descripcion = r.Descripcion,
            FechaHora = r.FechaHora,
            Lugar = r.Lugar,
            Estado = r.Estado
        };
    }
}