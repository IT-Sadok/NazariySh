using System.Net;
using BudgetAgent.Domain.Exceptions;

namespace BudgetAgent.Application.Exceptions;

public class OrderGatewayException(string message, Exception? innerException = null)
    : DomainException(message, HttpStatusCode.BadGateway, innerException);
