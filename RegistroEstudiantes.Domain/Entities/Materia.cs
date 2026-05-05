using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Domain.Entities
{
    public class Materia
    {

        public int MateriaId { get; set; }

        public string NombreMateria { get; set; } = string.Empty;

        public int Creditos { get; set; } = 3;

        public int ProfesorId { get; set; }

        public Profesor Profesor { get; set; } = null!;

        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
    }
}
