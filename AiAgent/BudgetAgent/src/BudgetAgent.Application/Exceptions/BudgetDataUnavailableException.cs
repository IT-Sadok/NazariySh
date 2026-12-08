using System.Net;
using BudgetAgent.Domain.Exceptions;

namespace BudgetAgent.Application.Exceptions;

public class BudgetDataUnavailableException(string message, Exception? innerException = null)
    : DomainException(message, HttpStatusCode.ServiceUnavailable, innerException);
