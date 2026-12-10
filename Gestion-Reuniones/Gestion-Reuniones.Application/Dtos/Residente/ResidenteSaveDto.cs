using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Reuniones.Application.Dtos.Residente
{
    public class ResidenteSaveDto
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string DocumentoIdentidad { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string UnidadVivienda { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}