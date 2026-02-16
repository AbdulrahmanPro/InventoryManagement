using Users.Domain.Common.Results;
using Users.Domain.Entities;

namespace Users.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<Result<UserManagement?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<UserManagement?>> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Result<UserManagement?>> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<UserManagement>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<bool>> ExistsAsync(string email, string username, CancellationToken cancellationToken = default);
    Task<Result<Updated>> AddAsync(UserManagement user, CancellationToken cancellationToken = default);
    Task<Result<Updated>> UpdateAsync(UserManagement user, CancellationToken cancellationToken = default);
    Task<Result<Updated>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
