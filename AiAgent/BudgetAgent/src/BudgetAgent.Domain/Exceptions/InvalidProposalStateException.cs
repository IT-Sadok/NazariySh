using System.Net;

namespace BudgetAgent.Domain.Exceptions;

public class InvalidProposalStateException(string message) : DomainException(message, HttpStatusCode.Conflict);
