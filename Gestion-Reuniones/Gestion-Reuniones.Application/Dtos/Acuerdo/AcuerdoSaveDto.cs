using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Dtos.Acuerdo
{
    public class AcuerdoSaveDto
    {
        public int ReunionId { get; set; }
        public int? ResidenteResponsableId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaLimite { get; set; }
        public string EstadoSeguimiento { get; set; } = "Pendiente";
    }
}