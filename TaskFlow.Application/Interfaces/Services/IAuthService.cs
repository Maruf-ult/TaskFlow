using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.AuthDTOs;

namespace TaskFlow.Application.Interfaces.Services
{
    public interface IAuthService
    {
        public Task<bool> RegisterAsync(RegisterDto request);
        public Task<string?> LoginAsync(LoginDto request);
    }
}
