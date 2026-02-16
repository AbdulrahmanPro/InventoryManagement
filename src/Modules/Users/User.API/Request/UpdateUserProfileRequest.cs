namespace Users.API.Request;

public class UpdateUserProfileRequest
{
    public Guid UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}