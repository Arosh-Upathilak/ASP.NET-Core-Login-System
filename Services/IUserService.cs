using CookieAuthApp.Models;
using CookieAuthApp.Dtos;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CookieAuthApp.Services
{
    public interface IUserService
    {
        Task<(bool Success, string Error)> RegisterAsync(RegisterUserDto dto);

        Task<User?> ValidateUserAsync(string email, string password);

        Task<User> GetOrCreateExternalUserAsync(
            ClaimsPrincipal principal);

        Task SignInAsync(HttpContext httpContext, User user);

        Task SignOutAsync(HttpContext httpContext);
    }
}
