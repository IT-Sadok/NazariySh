using System.Net;
using BudgetAgent.Domain.Exceptions;

namespace BudgetAgent.Application.Exceptions;

public class RunAccessDeniedException(string message) : DomainException(message, HttpStatusCode.Forbidden);
