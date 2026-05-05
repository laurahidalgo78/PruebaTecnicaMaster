using RegistroEstudiantes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Application.Interfaces.Repositories
{
    public interface IMateriaRepository
    {
        Task<List<Materia>> ObtenerTodasAsync();

        Task<List<Materia>> ObtenerPorIdsAsync(List<int> ids);
    }
}
