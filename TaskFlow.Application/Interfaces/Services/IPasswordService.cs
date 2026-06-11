using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Application.Interfaces.Services
{
    public interface IPasswordService
    {
        public string HashPassword(string password);
        public bool VerifyPassword(string password, string hashedPassword);
    }
}
