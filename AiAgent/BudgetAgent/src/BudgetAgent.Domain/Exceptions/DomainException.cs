using System.Net;

namespace BudgetAgent.Domain.Exceptions;

public abstract class DomainException(string message, HttpStatusCode statusCode, Exception? innerException = null) : Exception(message, innerException)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
