namespace GiaSach.Application.Common.Exceptions;

public sealed class ValidationAppException : Exception
{
    public ValidationAppException(IEnumerable<string> errors)
        : base("Validation failed.")
    {
        Errors = errors.ToArray();
    }

    public IReadOnlyCollection<string> Errors { get; }
}
