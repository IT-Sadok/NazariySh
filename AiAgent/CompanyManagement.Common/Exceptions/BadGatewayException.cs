using System.Net;

namespace CompanyManagement.Common.Exceptions;

public class BadGatewayException : DomainException
{
    public BadGatewayException(string message)
        : base(message, HttpStatusCode.BadGateway)
    {
    }

    public BadGatewayException(string message, Exception innerException)
        : base(message, HttpStatusCode.BadGateway, innerException)
    {
    }
}
