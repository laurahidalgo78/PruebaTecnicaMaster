using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Domain.Entities
{
    public class Profesor
    {
        public int ProfesorId { get; set; }

        public string NombreProfesor { get; set; } = string.Empty;

        public ICollection<Materia> Materias { get; set; } = new List<Materia>();
    }
}
