using Application.Contracts.Auth;
using Application.DTOs.Request.Account;
using Application.DTOs.Request.Users;
using Application.DTOs.Response.Users;
using AutoMapper;
using Domain.Entity;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Services.Auth
{
    public class AuthService : IAuth
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<UserResponseDTO?> RegisterAsync(CreateUserDTO request)
        {
            var existing = await _unitOfWork.Users.GetByFilterAsync(u => u.Name == request.Name);
            if (existing.Any()) return null;

            var defaultRole = (await _unitOfWork.Roles.GetByFilterAsync(r => r.Name == "Student")).FirstOrDefault();
            if (defaultRole == null) throw new Exception("Debes crear el rol 'Student' en la base de datos.");

            var user = _mapper.Map<User>(request);
            user.Status = "Active";
            user.RoleId = defaultRole.Id;
            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            user.Wallet = new Wallet { Balance = 0.0m };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveAsync();

            var response = _mapper.Map<UserResponseDTO>(user);
            response.RoleName = defaultRole.Name;

            return response;
        }

        public async Task<string?> LoginAsync(LoginRequestDTO request)
        {
            var user = (await _unitOfWork.Users.GetAllWithIncludesAsync(u => u.role))
                .FirstOrDefault(u => u.Name == request.EmailName || u.Email == request.EmailName);

            if (user == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed) return null;

            return CreateToken(user);
        }

        public async Task<bool> VerifyEmailAsync(string email)
        {
            var user = (await _unitOfWork.Users.GetByFilterAsync(u => u.Email == email)).FirstOrDefault();
            if (user == null || user.Status == "Active") return false;

            user.Status = "Active";
            user.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<bool> ChangePasswordAsync(int userIdFromToken, ChangePasswordDTO request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userIdFromToken);
            if (user == null || user.Email != request.Email) return false;

            var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.OldPassword);
            if (verification == PasswordVerificationResult.Failed) return false;

            user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);
            return await _unitOfWork.SaveAsync() > 0;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.role.Name)
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("AppSettings:Issuer"),
                audience: _configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public async Task<bool> BecomeContributorAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            if (user.RoleId == 2) return true;

            user.RoleId = 2;
            user.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Users.Update(user);

            var existingContributor = (await _unitOfWork.Contributors.GetByFilterAsync(c => c.UserId == userId)).FirstOrDefault();

            if (existingContributor == null)
            {
                var newContributor = new Domain.Entity.Contributor
                {
                    UserId = userId,
                    AvatarUrl = "default-avatar.png", 
                    Bio = "Nuevo contribuidor entusiasta"
                };
                await _unitOfWork.Contributors.AddAsync(newContributor);
            }

            return await _unitOfWork.SaveAsync() > 0;
        }
    }
}
