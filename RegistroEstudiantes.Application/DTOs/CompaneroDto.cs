using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Application.DTOs
{
    public class CompaneroDto
    {
        public string Materia { get; set; } = string.Empty;

        public List<string> Companeros { get; set; } = new();
    }
}
