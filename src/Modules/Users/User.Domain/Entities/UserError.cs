
using Users.Domain.Common;
using Users.Domain.Common.Results;

public static class UserError
{
    public const int UserType = 1;

    public static Error NotFound => Error.Create(UserType, "User.NotFound", "The user was not found.");
    public static Error InvalidEmail => Error.Create(UserType, "User.InvalidEmail", "The email provided is invalid.");
    public static Error InvalidPassword => Error.Create(UserType, "User.InvalidPassword", "The password provided is invalid.");
    public static Error EmailAlreadyExists => Error.Create(UserType, "User.EmailAlreadyExists", "A user with the same email already exists.");
    public static Error UsernameAlreadyExists => Error.Create(UserType, "User.UsernameAlreadyExists", "A user with the same username already exists.");
    public static Error InvalidUsername => Error.Create(UserType, "User.InvalidUsername", "The username provided is invalid.");
    public static Error EmailRequired => Error.Create(UserType, "User.EmailRequired", "Email is required.");
    public static Error UsernameRequired => Error.Create(UserType, "User.UsernameRequired", "Username is required.");
    public static Error SamePassword => Error.Create(UserType, "User.SamePassword", "The new password cannot be the same as the old password.");
    public static Error AlreadyActive => Error.Create(UserType, "User.AlreadyActive", "User is already active");
    public static Error AlreadyDeactivated => Error.Create(UserType, "User.AlreadyDeactivated", "User is already deactivated");
    public static Error RoleEmpty => Error.Create(UserType, "User.Role.Empty", "Role cannot be empty");
    public static Error RoleAlreadyExists => Error.Create(UserType, "User.Role.AlreadyExists", "User already has the role");
    public static Error RoleNotFound => Error.Create(UserType, "User.Role.NotFound", "User does not have the role");

}