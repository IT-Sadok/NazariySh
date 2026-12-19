using System.Net;

namespace CompanyManagement.Common.Exceptions;

public class ValidationException : DomainException
{
    public ValidationException(string message)
        : base(message, HttpStatusCode.BadRequest)
    {
    }

    public ValidationException(string message, Exception innerException)
        : base(message, HttpStatusCode.BadRequest, innerException)
    {
    }
}
