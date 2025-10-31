using aspiCore.Dtos.Auth;
using aspiCore.Dtos.User;
using aspiCore.Interfaces;
using aspiCore.Model;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace aspiCore.Services
{
    public class AuthService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        private readonly JwtService _jwtService;
        public AuthService(IUserRepository repo, IMapper mapper, JwtService jwtService)
        {
            _repo = repo;
            _mapper = mapper;
            _jwtService = jwtService;
        }
        public async Task<UserDto?> RegisterAsync(RegisterDto registerDto)
        {
            if (await _repo.ExistsAsync(registerDto.Email, registerDto.Username))
            {
                return null;
            }

            var createdUser = _mapper.Map<User>(registerDto);
            var hasher = new PasswordHasher<User>();
            createdUser.Password = hasher.HashPassword(createdUser, registerDto.Password);
            _repo.Add(createdUser);
            await _repo.SaveChangesAsync();
            return _mapper.Map<UserDto>(createdUser);
        }
        public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await _repo.GetByEmailAsync(loginDto.Email);
            if (user == null) return null;

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.Password, loginDto.Password);
            if (result == PasswordVerificationResult.Failed) return null;

            var accessToken = _jwtService.GenerateAccessToken(user.Id.ToString(), user.Username, user.Roles);
            var (refreshToken, refreshExpires) = _jwtService.GenerateRefreshToken();

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = refreshExpires
            };

        }
    }
}
