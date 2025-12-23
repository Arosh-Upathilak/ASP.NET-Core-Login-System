using CookieAuthApp.Models;

namespace CookieAuthApp.Repositories
{
    public interface IUserRepository
    {
        User? GetByEmail(string email);
        User? GetByEmailAndPassword(string email, string hashPassword);
        void Add(User user);
        Task SaveAsync();
    }
}
