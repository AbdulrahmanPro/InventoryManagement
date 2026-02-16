using Users.Domain.Common.Results;

namespace Users.Domain.Common.EventualConsistency;

public static class EventualConsistencyError
{
    public static Error From(string code, string description)
    {
        return Error.Failure(code, description);
    }
}
