using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Domain.Entities
{
    public class Inscripcion
    {

        public int InscripcionId { get; set; }

        public int EstudianteId { get; set; }

        public Estudiante Estudiante { get; set; } = null!;

        public int MateriaId { get; set; }

        public Materia Materia { get; set; } = null!;
    }
}
