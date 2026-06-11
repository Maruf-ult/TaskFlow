using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.AuthDTOs;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Services
{
    public class AuthService:IAuthService
    {
        private readonly IPasswordService _passwordService;
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;

        public AuthService(IPasswordService passwordService, ITokenService tokenService, IUserRepository userRepository)
        {
            _passwordService = passwordService;
            _tokenService = tokenService;
            _userRepository = userRepository;
        }

        public async Task<bool> RegisterAsync(RegisterDto request)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return false;
            }
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Email = request.Email,
                PasswordHash = _passwordService.HashPassword(request.Password),
                Role = UserRole.Member
            };
            await _userRepository.CreateAsync(user);

            return true;
        }
        public async Task<string?> LoginAsync(LoginDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
            {
                return null;
            }
            var isValidPasword = _passwordService.VerifyPassword(request.Password, user.PasswordHash);
            if (!isValidPasword)
            {
                return null;
            }
            return _tokenService.CreateToken(user);
        }
    }
}
