namespace Gestion_Reuniones.Application.Dtos.Asistencia
{
    public class AsistenciaDto : DtoBase
    {
        public int ReunionId { get; set; }
        public int ResidenteId { get; set; }
        public bool Asistio { get; set; }
        public DateTime? HoraLlegada { get; set; }
        public string Observaciones { get; set; } = string.Empty;
    }
}