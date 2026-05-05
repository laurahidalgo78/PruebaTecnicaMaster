using RegistroEstudiantes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Application.Interfaces.Repositories
{
    public interface IEstudianteRepository
    {
        Task<List<Estudiante>> ObtenerTodosAsync();

        Task<Estudiante?> ObtenerPorIdAsync(int id);

        Task CrearAsync(Estudiante estudiante);

        Task ActualizarAsync(Estudiante estudiante);

        Task EliminarAsync(int id);
    }
}
