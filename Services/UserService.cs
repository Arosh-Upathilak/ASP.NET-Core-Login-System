using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CookieAuthApp.Dtos;
using CookieAuthApp.Models;
using CookieAuthApp.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

namespace CookieAuthApp.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        // ---------- REGISTER ----------
        public async Task<(bool Success, string Error)> RegisterAsync(RegisterUserDto dto)
        {
            var existing = _repo.GetByEmail(dto.Email!);
            if (existing != null)
                return (false, "Email already exists");

            var user = new User
            {
                Username = dto.Username!,
                Email = dto.Email!,
                HashPassword = HashPassword(dto.HashPassword!),
                Role = "User"
            };

            _repo.Add(user);
            await _repo.SaveAsync();

            return (true, "");
        }

        // ---------- LOGIN ----------
        public async Task<User?> ValidateUserAsync(string email, string password)
        {
            var hash = HashPassword(password);
            return _repo.GetByEmailAndPassword(email, hash);
        }

        // ---------- MICROSOFT LOGIN ----------
        public async Task<User> GetOrCreateExternalUserAsync(
            ClaimsPrincipal principal)
        {
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            var name = principal.FindFirst(ClaimTypes.Name)?.Value ?? email;

            if (email == null)
                throw new Exception("Email not provided by external login");

            var user = _repo.GetByEmail(email);

            if (user != null)
                return user;

            user = new User
            {
                Username = name!,
                Email = email,
                HashPassword = "",
                Role = "User"
            };

            _repo.Add(user);
            await _repo.SaveAsync();

            return user;
        }

        // ---------- SIGN IN ----------
        public async Task SignInAsync(HttpContext httpContext, User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.Id.ToString())
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }

        // ---------- SIGN OUT ----------
        public async Task SignOutAsync(HttpContext httpContext)
        {
            await httpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
        }

        // ---------- PASSWORD HASH ----------
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}
