namespace Gestion_Reuniones.Application.Dtos.Reunion
{
    public class ReunionDto : DtoBase
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }
}