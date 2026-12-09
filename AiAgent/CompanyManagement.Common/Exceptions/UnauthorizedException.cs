using System.Net;

namespace CompanyManagement.Common.Exceptions;

public class UnauthorizedException : DomainException
{
    public UnauthorizedException(string message)
        : base(message, HttpStatusCode.Unauthorized)
    {
    }

    public UnauthorizedException(string message, Exception innerException)
        : base(message, HttpStatusCode.Unauthorized, innerException)
    {
    }
}
