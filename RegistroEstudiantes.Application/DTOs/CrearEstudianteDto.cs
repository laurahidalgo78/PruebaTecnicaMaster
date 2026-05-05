using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Application.DTOs
{
    public class CrearEstudianteDto
    {
        public string NombreCompleto { get; set; } = string.Empty;

        public string Documento { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public List<int> MateriasId { get; set; } = new();
    }
}
