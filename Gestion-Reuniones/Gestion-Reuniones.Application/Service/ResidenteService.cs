using System.Text.RegularExpressions;
using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Core;
using Gestion_Reuniones.Application.Dtos.Residente;
using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Interfaces;

namespace Gestion_Reuniones.Application.Service
{
    public class ResidenteService : BaseService<ResidenteDto, ResidenteSaveDto, ResidenteUpdateDto>, IResidenteService
    {
        private readonly IResidenteRepository _repository;

        public ResidenteService(IResidenteRepository repository) => _repository = repository;

        private static string? ValidarCampos(ResidenteSaveDto dto)
        {
            if (dto == null)
                return "Los datos del residente son requeridos.";

            if (string.IsNullOrWhiteSpace(dto.NombreCompleto) || dto.NombreCompleto.Trim().Length < 3)
                return "El nombre completo es obligatorio y debe tener al menos 3 caracteres.";

            if (dto.NombreCompleto.Length > 150)
                return "El nombre completo no puede exceder los 150 caracteres.";

            if (string.IsNullOrWhiteSpace(dto.DocumentoIdentidad) || dto.DocumentoIdentidad.Trim().Length < 6)
                return "El documento de identidad es obligatorio y debe tener al menos 6 caracteres.";

            if (string.IsNullOrWhiteSpace(dto.Telefono) || !Regex.IsMatch(dto.Telefono, @"^[0-9+\-\s()]{7,20}$"))
                return "El teléfono es obligatorio y debe tener entre 7 y 20 dígitos válidos.";

            if (string.IsNullOrWhiteSpace(dto.Correo) || !Regex.IsMatch(dto.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "El correo electrónico es obligatorio y debe tener un formato válido.";

            if (string.IsNullOrWhiteSpace(dto.UnidadVivienda) || dto.UnidadVivienda.Length > 50)
                return "La unidad de vivienda es obligatoria y no puede exceder los 50 caracteres.";

            return null;
        }

        public override async Task<ServiceResult<IEnumerable<ResidenteDto>>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return ServiceResult<IEnumerable<ResidenteDto>>.Ok(items.Select(MapToDto));
        }
        public async Task<ServiceResult<IEnumerable<ResidenteDto>>> GetAllAsync(bool soloActivos)
        {
            var items = await _repository.GetAllAsync();
            var filtrados = soloActivos ? items.Where(r => r.Activo) : items;
            return ServiceResult<IEnumerable<ResidenteDto>>.Ok(filtrados.Select(MapToDto));
        }

        public override async Task<ServiceResult<ResidenteDto>> GetByIdAsync(int id)
        {
            if (id <= 0) return ServiceResult<ResidenteDto>.Fail("El Id debe ser mayor a 0.");

            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return ServiceResult<ResidenteDto>.Fail($"No se encontró el residente con Id {id}.");

            return ServiceResult<ResidenteDto>.Ok(MapToDto(entity));
        }

        public override async Task<ServiceResult<ResidenteDto>> SaveAsync(ResidenteSaveDto dto)
        {
            var error = ValidarCampos(dto);
            if (error != null) return ServiceResult<ResidenteDto>.Fail(error);

            var duplicado = await _repository.GetByDocumentoAsync(dto.DocumentoIdentidad.Trim());
            if (duplicado != null)
                return ServiceResult<ResidenteDto>.Fail($"Ya existe un residente con el documento '{dto.DocumentoIdentidad}'.");

            var entity = new Residente(
         dto.NombreCompleto.Trim(),
         dto.DocumentoIdentidad.Trim(),
         dto.Telefono.Trim(),
         dto.Correo.Trim(),
         dto.UnidadVivienda.Trim(),
         dto.Activo
                                         );

            await _repository.AddAsync(entity);
            return ServiceResult<ResidenteDto>.Ok(MapToDto(entity), "Residente registrado correctamente.");
        }

        public override async Task<ServiceResult<ResidenteDto>> UpdateAsync(ResidenteUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return ServiceResult<ResidenteDto>.Fail("El Id del residente debe ser mayor a 0.");

            var error = ValidarCampos(dto);
            if (error != null) return ServiceResult<ResidenteDto>.Fail(error);

            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) return ServiceResult<ResidenteDto>.Fail($"No se encontró el residente con Id {dto.Id}.");

            var duplicado = await _repository.GetByDocumentoAsync(dto.DocumentoIdentidad.Trim());
            if (duplicado != null && duplicado.Id != dto.Id)
                return ServiceResult<ResidenteDto>.Fail($"Otro residente ya tiene el documento '{dto.DocumentoIdentidad}'.");

            existing.NombreCompleto = dto.NombreCompleto.Trim();
            existing.DocumentoIdentidad = dto.DocumentoIdentidad.Trim();
            existing.Telefono = dto.Telefono.Trim();
            existing.Correo = dto.Correo.Trim();
            existing.UnidadVivienda = dto.UnidadVivienda.Trim();
            existing.Activo = dto.Activo;

            await _repository.UpdateAsync(existing);
            return ServiceResult<ResidenteDto>.Ok(MapToDto(existing), "Residente actualizado correctamente.");
        }

        public override async Task<ServiceResult<bool>> RemoveAsync(int id)
        {
            if (id <= 0) return ServiceResult<bool>.Fail("El Id debe ser mayor a 0.");

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return ServiceResult<bool>.Fail($"No se encontró el residente con Id {id}.");

            await _repository.DeleteAsync(id);
            return ServiceResult<bool>.Ok(true, "Residente eliminado correctamente.");
        }

        private static ResidenteDto MapToDto(Residente r) => new()
        {
            Id = r.Id,
            NombreCompleto = r.NombreCompleto,
            DocumentoIdentidad = r.DocumentoIdentidad,
            Telefono = r.Telefono,
            Correo = r.Correo,
            UnidadVivienda = r.UnidadVivienda,
            Activo = r.Activo
        };
    }
}