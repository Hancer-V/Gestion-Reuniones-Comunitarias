namespace Gestion_Reuniones.Application.Dtos.Acuerdo
{
    public class AcuerdoDto : DtoBase
    {
        public int ReunionId { get; set; }
        public int? ResidenteResponsableId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaLimite { get; set; }
        public string EstadoSeguimiento { get; set; } = string.Empty;
    }
}