using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Dtos.Asistencia
{
    public class AsistenciaUpdateDto : AsistenciaSaveDto
    {
        public int Id { get; set; }
    }
}