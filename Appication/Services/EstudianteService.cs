using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class EstudianteService
    {
        private readonly IEstudianteRepository _repo;

        public EstudianteService(IEstudianteRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Estudiante>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Estudiante?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public async Task<Estudiante> CreateAsync(Estudiante estudiante)
        {
            Validar(estudiante);
            estudiante.Id = 0;
            return await _repo.AddAsync(estudiante);
        }

        public async Task UpdateAsync(int id, Estudiante estudiante)
        {
            if (id != estudiante.Id)
                throw new ArgumentException("Id no coincide");

            Validar(estudiante);
            await _repo.UpdateAsync(estudiante);
        }

        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

        private static void Validar(Estudiante e)
        {
            if (string.IsNullOrWhiteSpace(e.Cedula))
                throw new ArgumentException("La cédula es obligatoria");

            if (string.IsNullOrWhiteSpace(e.Nombres))
                throw new ArgumentException("Los nombres son obligatorios");

            if (string.IsNullOrWhiteSpace(e.Apellidos))
                throw new ArgumentException("Los apellidos son obligatorios");

            if (string.IsNullOrWhiteSpace(e.LugarVive))
                throw new ArgumentException("El lugar de residencia es obligatorio");

            if (e.Edad <= 0)
                throw new ArgumentException("La edad debe ser mayor a 0");
        }
    }
}
