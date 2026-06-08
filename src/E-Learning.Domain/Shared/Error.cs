namespace E_Learning.Domain.Shared;

public enum ErrorType
{
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5,
    Failure = 6,
    ServerError = 7
}

public class Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }

    public Error(string code, string message, ErrorType type)
    {
        Code = code;
        Message = message;
        Type = type;
    }

    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
    public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.", ErrorType.Failure);
}

public class ValidationErrorDetail
{
    public string PropertyName { get; }
    public string ErrorMessage { get; }

    public ValidationErrorDetail(string propertyName, string errorMessage)
    {
        PropertyName = propertyName;
        ErrorMessage = errorMessage;
    }
}

public class ValidationError : Error
{
    public IEnumerable<ValidationErrorDetail> Errors { get; }

    public ValidationError(IEnumerable<ValidationErrorDetail> errors)
        : base("2001", "Validation failed", ErrorType.Validation)
    {
        Errors = errors;
    }
}
