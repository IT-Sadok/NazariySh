using System.Net;
using BudgetAgent.Domain.Exceptions;

namespace BudgetAgent.Application.Exceptions;

public class ProposalNotFoundException(string id) : DomainException($"Proposal '{id}' was not found.", HttpStatusCode.NotFound);
