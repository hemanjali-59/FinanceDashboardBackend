using FinanceDashboardBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceDashboardBackend.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(x => x.Role)
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.Email,
                    x.IsActive,
                    Role = x.Role!.Name
                })
                .ToListAsync();
        }

        public async Task<string> ToggleUserStatusAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return $"User status updated. Active = {user.IsActive}";
        }
    }
}