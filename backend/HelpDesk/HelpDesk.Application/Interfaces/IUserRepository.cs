using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);

        Task<User?> GetByEmailAsync(string email);

    }
}
