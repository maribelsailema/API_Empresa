using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly AppDbContext _context;

        public EstudianteRepository(AppDbContext context)
        {
            _context = context;
        }

         public async Task<List<Estudiante>> GetAllAsync()
            => await _context.Estudiantes.AsNoTracking().ToListAsync();

       

        public async Task<Estudiante?> GetByIdAsync(int id)
            => await _context.Estudiantes.FindAsync(id);

        public async Task<Estudiante> AddAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
            return estudiante;
        }

        public async Task UpdateAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Update(estudiante);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var e = await _context.Estudiantes.FindAsync(id);

            if (e == null) return;

            _context.Estudiantes.Remove(e);
            await _context.SaveChangesAsync();
        }
    }
}
