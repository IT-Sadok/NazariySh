namespace BudgetAgent.Domain.Grounding;

public record GroundingResult(bool IsGrounded, IReadOnlyList<string> UngroundedFigures, int FiguresChecked);
