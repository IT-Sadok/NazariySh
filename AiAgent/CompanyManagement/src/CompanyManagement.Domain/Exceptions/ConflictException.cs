using System.Net;

namespace CompanyManagement.Domain.Exceptions;

public class ConflictException : DomainException
{
    public ConflictException(string message)
        : base(message, HttpStatusCode.Conflict)
    {
    }
}
