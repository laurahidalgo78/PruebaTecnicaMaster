using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Domain.Entities
{
    public class Estudiante
    {
        public int EstudianteId { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string Documento { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
    }
}
