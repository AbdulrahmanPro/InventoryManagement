using Microsoft.EntityFrameworkCore;
using Users.Application.Common.Interfaces;
using Users.Domain.Common.Results;
using Users.Domain.Entities;
using Users.Infrastructure.Persistence;

namespace Users.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _context;

    public UserRepository(UserDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserManagement?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            return user;
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.GetByIdAsync",
                description: $"Error retrieving user: {ex.Message}"
            );
        }
    }

    public async Task<Result<UserManagement?>> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);

            return user;
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.GetByEmailAsync",
                description: $"Error retrieving user: {ex.Message}"
            );
        }
    }

    public async Task<Result<UserManagement?>> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

            return user;
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.GetByUsernameAsync",
                description: $"Error retrieving user: {ex.Message}"
            );
        }
    }

    public async Task<Result<IEnumerable<UserManagement>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var users = await _context.Users
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return users;
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.GetAllAsync",
                description: $"Error retrieving users: {ex.Message}"
            );
        }
    }

    public async Task<Result<bool>> ExistsAsync(string email, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var exists = await _context.Users
                .AnyAsync(u => u.Email == email.ToLowerInvariant() || u.Username == username, cancellationToken);

            return exists;
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.ExistsAsync",
                description: $"Error checking user existence: {ex.Message}"
            );
        }
    }

    public async Task<Result<Updated>> AddAsync(UserManagement user, CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return ResultStatus.Updated;
        }
        catch (DbUpdateException ex)
        {
            return Error.Conflict(
                code: "UserRepository.AddAsync",
                description: $"Error adding user: {ex.Message}"
            );
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.AddAsync",
                description: $"Error adding user: {ex.Message}"
            );
        }
    }

    public async Task<Result<Updated>> UpdateAsync(UserManagement user, CancellationToken cancellationToken = default)
    {
        try
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);

            return ResultStatus.Updated;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            return Error.Conflict(
                code: "UserRepository.UpdateAsync",
                description: $"Concurrency error updating user: {ex.Message}"
            );
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.UpdateAsync",
                description: $"Error updating user: {ex.Message}"
            );
        }
    }

    public async Task<Result<Updated>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _context.Users.FindAsync(new object[] { id }, cancellationToken);
            if (user == null)
            {
                return Error.NotFound(
                    code: "UserRepository.DeleteAsync",
                    description: $"User with ID {id} not found"
                );
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);

            return ResultStatus.Updated;
        }
        catch (Exception ex)
        {
            return Error.Unexpected(
                code: "UserRepository.DeleteAsync",
                description: $"Error deleting user: {ex.Message}"
            );
        }
    }
}