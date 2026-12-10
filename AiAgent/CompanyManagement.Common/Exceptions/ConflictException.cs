using System.Net;

namespace CompanyManagement.Common.Exceptions;

public class ConflictException : DomainException
{
    public ConflictException(string message)
        : base(message, HttpStatusCode.Conflict)
    {
    }

    public ConflictException(string message, Exception innerException)
        : base(message, HttpStatusCode.Conflict, innerException)
    {
    }
}
