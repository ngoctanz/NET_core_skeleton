using aspiCore.Model;

namespace aspiCore.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByEmailAsync(string email);
        void Add(User user);
        void Delete(User user);
        Task<bool> ExistsAsync(string email, string username);
        Task<int> SaveChangesAsync();
    }
}
