using aspiCore.Dtos.User;
using aspiCore.Interfaces;
using AutoMapper;

namespace aspiCore.Services
{
    public class UserService
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _repo;
        public UserService(IMapper mapper, IUserRepository repo)
        {
            _mapper = mapper;
            _repo = repo;
        }

        public async Task<List<UserDto>> GetAll()
        {
            var users = await _repo.GetAllAsync();
            return users.Select(u => _mapper.Map<UserDto>(u)).ToList();
        }
        public async Task<UserDto?> GetByEmail(string email)
        {
            var user = await _repo.GetByEmailAsync(email);
            if (user == null) return null;
            return _mapper.Map<UserDto>(user);
        }
        public async Task<UserDto?> DeleteUserAsync(string email)
        {
            var user = await _repo.GetByEmailAsync(email);
            if (user == null) return null;
            _repo.Delete(user);
            await _repo.SaveChangesAsync();
            return _mapper.Map<UserDto>(user);
        }
    }
}
