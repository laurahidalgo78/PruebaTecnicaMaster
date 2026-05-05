using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Application.DTOs
{
    public class EstudianteReponseDto
    {
        public int EstudianteId { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string Documento { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public List<string> Materias { get; set; } = new();
    }
}
