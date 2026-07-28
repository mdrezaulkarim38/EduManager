using EduManager.Application.Interfaces.Repositories;
using EduManager.Domain.Entities;
using EduManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduManager.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetByIdAsync(Guid id)
            => await _context.Students
                .Include(s => s.User)
                .Include(s => s.SchoolClass)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<Student?> GetByUserIdAsync(Guid userId)
            => await _context.Students
                .Include(s => s.User)
                .Include(s => s.SchoolClass)
                .FirstOrDefaultAsync(s => s.UserId == userId);

        public async Task<IEnumerable<Student>> GetAllAsync()
            => await _context.Students
                .Include(s => s.User)
                .Include(s => s.SchoolClass)
                .ToListAsync();

        public async Task<IEnumerable<Student>> GetByClassIdAsync(Guid classId)
            => await _context.Students
                .Include(s => s.User)
                .Where(s => s.ClassId == classId)
                .ToListAsync();

        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Student student)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}
