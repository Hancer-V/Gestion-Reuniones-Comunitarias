using Gestion_Reuniones.Domain.Core;

namespace Gestion_Reuniones.Domain.Entities
{
    public class Reunion : BaseEntity
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public string Estado { get; set; } = "Programada";

        public Reunion() { }

        public Reunion(string titulo, string descripcion, DateTime fechaHora, string lugar, string estado = "Programada")
        {
            Titulo = titulo;
            Descripcion = descripcion;
            FechaHora = fechaHora;
            Lugar = lugar;
            Estado = estado;
        }
    }
}
