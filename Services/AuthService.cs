using FinanceDashboardBackend.Data;
using FinanceDashboardBackend.DTOs.Auth;
using FinanceDashboardBackend.Helpers;
using FinanceDashboardBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceDashboardBackend.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public AuthService(AppDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        public async Task<string> RegisterAsync(RegisterRequestDto dto)
        {
            if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
                throw new Exception("Email already exists.");

            var role = await _context.Roles.FindAsync(dto.RoleId);
            if (role == null)
                throw new Exception("Invalid role.");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                RoleId = dto.RoleId,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return "User registered successfully.";
        }

        public async Task<string> LoginAsync(LoginRequestDto dto)
        {
            var user = await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null || !PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
                throw new Exception("Invalid email or password.");

            if (!user.IsActive)
                throw new Exception("User is inactive.");

            return _jwtHelper.GenerateToken(user, user.Role!.Name);
        }
    }
}