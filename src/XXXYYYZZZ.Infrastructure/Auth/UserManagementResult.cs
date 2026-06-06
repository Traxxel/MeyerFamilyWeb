namespace XXXYYYZZZ.Infrastructure.Auth;

public sealed class UserManagementResult<T>
{
    private UserManagementResult(bool succeeded, T? value, IReadOnlyCollection<string> errors)
    {
        Succeeded = succeeded;
        Value = value;
        Errors = errors;
    }

    public bool Succeeded { get; }

    public T? Value { get; }

    public IReadOnlyCollection<string> Errors { get; }

    public static UserManagementResult<T> Success(T value) => new(true, value, Array.Empty<string>());

    public static UserManagementResult<T> Failure(params string[] errors) => new(false, default, errors);

    public static UserManagementResult<T> Failure(IEnumerable<string> errors) => new(false, default, errors.ToArray());
}
