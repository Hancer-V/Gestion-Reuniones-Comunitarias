using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Dtos.Reunion
{
    public class ReunionUpdateDto : ReunionSaveDto
    {
        public int Id { get; set; }
    }
}