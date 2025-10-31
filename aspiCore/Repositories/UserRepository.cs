using aspiCore.Data;
using aspiCore.Interfaces;
using aspiCore.Model;
using Microsoft.EntityFrameworkCore;

namespace aspiCore.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;
        public UserRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public void Delete(User user)
        {
            _context.Users.Remove(user);
        }
        public async Task<bool> ExistsAsync(string email, string username)
        {
            return await _context.Users.AnyAsync(u => u.Email == email || u.Username == username);
        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.Include(u => u.Roles).AsNoTracking().ToListAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.Include(u => u.Roles).AsNoTracking().FirstOrDefaultAsync(s => s.Email == email); ;
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}