using EduManager.Application.Interfaces.Repositories;
using EduManager.Domain.Entities;
using EduManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduManager.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(Guid id)
            => await _context.Users.FindAsync(id);

        public async Task<User?> GetByEmailAsync(string email)
            => await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<IEnumerable<User>> GetAllAsync()
            => await _context.Users.ToListAsync();

        public async Task<IEnumerable<User>> GetByRoleAsync(string role)
            => await _context.Users.Where(u => u.Role.ToString() == role).ToListAsync();

        public async Task<IEnumerable<User>> GetByInstitutionAsync(Guid institutionId)
            => await _context.Users.Where(u => u.InstitutionId == institutionId).ToListAsync();

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
