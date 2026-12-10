using System.Net;

namespace CompanyManagement.Common.Exceptions;

public class ServiceUnavailableException : DomainException
{
    public ServiceUnavailableException(string message)
        : base(message, HttpStatusCode.ServiceUnavailable)
    {
    }

    public ServiceUnavailableException(string message, Exception innerException)
        : base(message, HttpStatusCode.ServiceUnavailable, innerException)
    {
    }
}
