using System.Net;
using BudgetAgent.Domain.Exceptions;

namespace BudgetAgent.Api.ExceptionHandling;

public class MissingUserException() : DomainException("The X-User-Id header is required.", HttpStatusCode.Unauthorized);
