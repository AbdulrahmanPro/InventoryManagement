using SharedKernel.Common.Results;

namespace SharedKernel.Common.EventualConsistency;

public static class EventualConsistencyError
{
    public static Error From(string code, string description)
    {
        return Error.Failure(code, description);
    }
}
