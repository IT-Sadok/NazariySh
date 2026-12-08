using System.Net;
using BudgetAgent.Domain.Exceptions;

namespace BudgetAgent.Application.Exceptions;

public class ProposalAccessDeniedException(string message) : DomainException(message, HttpStatusCode.Forbidden);
