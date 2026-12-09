using System.Net;

namespace CompanyManagement.Common.Exceptions;

public class NotFoundException : DomainException
{
    public NotFoundException(string message)
        : base(message, HttpStatusCode.NotFound)
    {
    }

    public NotFoundException(string message, Exception innerException)
        : base(message, HttpStatusCode.NotFound, innerException)
    {
    }
}
