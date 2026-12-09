using System.Net;

namespace CompanyManagement.Common.Exceptions;

public class ForbiddenException : DomainException
{
    public ForbiddenException(string message)
        : base(message, HttpStatusCode.Forbidden)
    {
    }

    public ForbiddenException(string message, Exception innerException)
        : base(message, HttpStatusCode.Forbidden, innerException)
    {
    }
}
