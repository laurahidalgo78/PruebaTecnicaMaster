using RegistroEstudiantes.Application.DTOs;
using RegistroEstudiantes.Application.Interfaces.Repositories;
using RegistroEstudiantes.Application.Interfaces.Services;
using RegistroEstudiantes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEstudiantes.Application.Services
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IEstudianteRepository _estudianteRepository;
        private readonly IMateriaRepository _materiaRepository;

        public EstudianteService(
            IEstudianteRepository estudianteRepository,
            IMateriaRepository materiaRepository)
        {
            _estudianteRepository = estudianteRepository;
            _materiaRepository = materiaRepository;
        }

        public async Task CrearEstudianteAsync(CrearEstudianteDto dto)
        {
            // Regla 1: Máximo 3 materias
            if (dto.MateriasId.Count != 3)
                throw new Exception("El estudiante debe seleccionar 3 materias.");

            var materias = await _materiaRepository.ObtenerPorIdsAsync(dto.MateriasId);

            // Regla 2: Validar profesores diferentes
            var profesoresUnicos = materias
                .Select(m => m.ProfesorId)
                .Distinct()
                .Count();

            if (profesoresUnicos != 3)
                throw new Exception("No puede seleccionar materias con el mismo profesor.");

            // Regla 3: Créditos
            var totalCreditos = materias.Sum(m => m.Creditos);

            if (totalCreditos > 9)
                throw new Exception("No puede superar 9 créditos.");

            var estudiante = new Estudiante
            {
                NombreCompleto = dto.NombreCompleto,
                Documento = dto.Documento,
                Correo = dto.Correo,
                Inscripciones = dto.MateriasId.Select(id => new Inscripcion
                {
                    MateriaId = id
                }).ToList()
            };

            await _estudianteRepository.CrearAsync(estudiante);
        }

        public async Task<List<EstudianteReponseDto>> ObtenerTodosAsync()
        {
            var estudiantes = await _estudianteRepository.ObtenerTodosAsync();

            return estudiantes.Select(e => new EstudianteReponseDto
            {
                EstudianteId = e.EstudianteId,
                NombreCompleto = e.NombreCompleto,
                Documento = e.Documento,
                Correo = e.Correo,
                Materias = e.Inscripciones.Select(i => i.Materia.NombreMateria).ToList()
            }).ToList();
        }

        public async Task<EstudianteReponseDto?> ObtenerPorIdAsync(int id)
        {
            var estudiante = await _estudianteRepository.ObtenerPorIdAsync(id);

            if (estudiante == null) return null;

            return new EstudianteReponseDto
            {
                EstudianteId = estudiante.EstudianteId,
                NombreCompleto = estudiante.NombreCompleto,
                Documento = estudiante.Documento,
                Correo = estudiante.Correo,
                Materias = estudiante.Inscripciones.Select(i => i.Materia.NombreMateria).ToList()
            };
        }

        public async Task EliminarAsync(int id)
        {
            await _estudianteRepository.EliminarAsync(id);
        }

        public async Task<List<CompaneroDto>> ObtenerCompanerosAsync(int estudianteId)
        {
            var estudiante = await _estudianteRepository.ObtenerPorIdAsync(estudianteId);

            if (estudiante == null)
                throw new Exception("Estudiante no encontrado.");

            return estudiante.Inscripciones
                .Select(i => new CompaneroDto
                {
                    Materia = i.Materia.NombreMateria,
                    Companeros = i.Materia.Inscripciones
                        .Where(x => x.EstudianteId != estudianteId)
                        .Select(x => x.Estudiante.NombreCompleto)
                        .Distinct()
                        .ToList()
                }).ToList();
        }
    }
}
