using RegistroEstudiantes.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Application.Interfaces.Services
{
    public interface IEstudianteService
    {
        Task CrearEstudianteAsync(CrearEstudianteDto dto);

        Task<List<EstudianteReponseDto>> ObtenerTodosAsync();

        Task<EstudianteReponseDto?> ObtenerPorIdAsync(int id);

        Task EliminarAsync(int id);

        Task<List<CompaneroDto>> ObtenerCompanerosAsync(int estudianteId);
    }
}
