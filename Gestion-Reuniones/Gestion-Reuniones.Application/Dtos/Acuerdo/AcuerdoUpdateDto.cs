using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Dtos.Acuerdo
{
    public class AcuerdoUpdateDto : AcuerdoSaveDto
    {
        public int Id { get; set; }
    }
}