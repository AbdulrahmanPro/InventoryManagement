using Users.Domain.Common;
using Users.Domain.Common.Results;
using Users.Domain.Events;

namespace Users.Domain.Entities;

public class UserManagement : AggregateRoot
{
    public string Email { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public ICollection<string> Roles { get; private set; }

    private UserManagement() : base() // For EF Core
    {
        Email = string.Empty;
        Username = string.Empty;
        PasswordHash = string.Empty;
        Roles = new List<string>();
    }

    private UserManagement(
        string email,
        string username,
        string passwordHash,
        string? firstName,
        string? lastName) : base()
    {
        Email = email.ToLowerInvariant();
        Username = username;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        IsActive = true;
        Roles = new List<string>();
    }

    public static Result<UserManagement> Create(
        string email,
        string username,
        string passwordHash,
        string? firstName = null,
        string? lastName = null)
    {

        // Validate email
        if (string.IsNullOrWhiteSpace(email))
            return UserError.EmailRequired;
        else if (!IsValidEmail(email))
            return UserError.InvalidEmail;
        // Validate password hash
        if (string.IsNullOrWhiteSpace(passwordHash))
            return UserError.InvalidPassword;



        var user = new UserManagement(email, username, passwordHash, firstName, lastName);
        user.AddDomainEvent(new UserCreatedDomainEvent(user.Id));
        return user;
    }

    public Result<Updated> UpdateProfile(string? firstName, string? lastName)
    {
        FirstName = firstName;
        LastName = lastName;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new UserProfileUpdatedDomainEvent(Id, firstName, lastName));

        return ResultStatus.Updated;
    }

    public Result<Updated> ChangePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            return UserError.InvalidPassword;

        if (newPasswordHash == PasswordHash)
        {
            return UserError.SamePassword;
        }

        PasswordHash = newPasswordHash;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new UserPasswordChangedDomainEvent(Id));

        return ResultStatus.Updated;
    }

    public Result<Updated> Deactivate()
    {
        if (!IsActive)
        {
            return UserError.AlreadyDeactivated;
        }

        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new UserDeactivatedDomainEvent(Id));

        return ResultStatus.Updated;
    }

    public Result<Updated> Activate()
    {
        if (IsActive)
        {
            return UserError.AlreadyActive;
        }

        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new UserActivatedDomainEvent(Id));

        return ResultStatus.Updated;
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public Result<Updated> AddRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return UserError.RoleEmpty;
        }

        if (Roles.Contains(role))
        {
            return UserError.RoleAlreadyExists;
        }

        Roles.Add(role);
        UpdatedAtUtc = DateTime.UtcNow;

        return ResultStatus.Updated;
    }

    public Result<Updated> RemoveRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return UserError.RoleEmpty;
        }

        if (!Roles.Contains(role))
        {
            return UserError.RoleNotFound;

        }

        Roles.Remove(role);
        UpdatedAtUtc = DateTime.UtcNow;

        return ResultStatus.Updated;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}