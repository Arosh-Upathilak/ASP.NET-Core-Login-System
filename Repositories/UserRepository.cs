using CookieAuthApp.Data;
using CookieAuthApp.Models;

namespace CookieAuthApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public User? GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public User? GetByEmailAndPassword(string email, string hashPassword)
        {
            return _context.Users.FirstOrDefault(u =>
                u.Email == email && u.HashPassword == hashPassword);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
