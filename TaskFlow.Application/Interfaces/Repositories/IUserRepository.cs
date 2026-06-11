
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email);

        public Task<User?> GetByIdAsync(Guid id);
        public Task<User> CreateAsync(User User);
    }
}
