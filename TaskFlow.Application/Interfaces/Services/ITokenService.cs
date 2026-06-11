using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Domain.Entities;


namespace TaskFlow.Application.Interfaces.Services
{
    public interface ITokenService
    {
       string CreateToken(User user);
    }
}
