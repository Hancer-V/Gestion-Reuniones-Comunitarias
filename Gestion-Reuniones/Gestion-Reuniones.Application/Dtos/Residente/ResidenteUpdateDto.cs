using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Dtos.Residente
{
    public class ResidenteUpdateDto : ResidenteSaveDto
    {
        public int Id { get; set; }
    }
}