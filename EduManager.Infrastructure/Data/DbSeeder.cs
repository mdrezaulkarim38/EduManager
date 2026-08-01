using EduManager.Application.Services;
using EduManager.Domain.Entities;
using EduManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EduManager.Infrastructure.Data
{
    public static class DbSeeder
    {
        public const string SystemAdminEmail = "systemadmin@edumanager.com";
        public const string SystemAdminPassword = "Admin@123";

        public static async Task SeedAsync(AppDbContext context)
        {
            if (!await context.Users.AnyAsync(u => u.Email == SystemAdminEmail))
            {
                var systemAdmin = new User
                {
                    FullName = "System Administrator",
                    Email = SystemAdminEmail,
                    PasswordHash = AuthService.HashPassword(SystemAdminPassword),
                    Role = UserRole.SystemAdmin
                };
                context.Users.Add(systemAdmin);
            }

            await context.SaveChangesAsync();
        }
    }
}
