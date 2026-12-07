using System.Net;

namespace CompanyManagement.Domain.Exceptions;

public class ValidationException : DomainException
{
    public ValidationException(string message)
        : base(message, HttpStatusCode.BadRequest)
    {
    }
}
