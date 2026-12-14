using System.Globalization;
using System.Text.RegularExpressions;

namespace BudgetAgent.Domain.Grounding;

public partial class NumberGroundingValidator : INumberGroundingValidator
{
    private const string Months = @"(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Sept|Oct|Nov|Dec)[a-z]*\.?";

    [GeneratedRegex(@"\b\d{4}-\d{2}-\d{2}(?:T[\d:.]+(?:Z|[+-]\d{2}:\d{2})?)?\b")]
    private static partial Regex IsoDate();

    [GeneratedRegex(Months + @"\s+\d{1,2}(?:st|nd|rd|th)?(?:,?\s+\d{4})?\b|\b\d{1,2}(?:st|nd|rd|th)?\s+" + Months + @"(?:,?\s+\d{4})?")]
    private static partial Regex NamedDate();

    [GeneratedRegex(@"\b[A-Za-z][A-Za-z_]*[-_]?\d[\w-]*")]
    private static partial Regex Identifier();

    [GeneratedRegex(@"(?<![\d.,])(?<int>\d{1,3}(?:,\d{3})+|\d+)(?<frac>\.\d+)?(?<pct>\s?%)?")]
    private static partial Regex AnswerNumber();

    [GeneratedRegex(@"-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?")]
    private static partial Regex SourceNumber();

    [GeneratedRegex(@"\d{1,3}(?:,\d{3})+(?:\.\d+)?")]
    private static partial Regex GroupedSourceNumber();

    public GroundingResult Validate(string answer, IEnumerable<string> sources)
    {
        ArgumentNullException.ThrowIfNull(answer);
        ArgumentNullException.ThrowIfNull(sources);

        // Both scans are kept, so JSON such as [1,234] still yields 1 and 234 as well as 1234.
        var corpus = sources
            .Select(s => s ?? string.Empty)
            .SelectMany(s => SourceNumber().Matches(s).Concat(GroupedSourceNumber().Matches(s)))
            .Select(m => decimal.TryParse(m.Value.Replace(",", string.Empty), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? (decimal?)Math.Abs(v) : null)
            .Where(v => v.HasValue)
            .Select(v => v!.Value)
            .Distinct()
            .ToList();

        var cleaned = IsoDate().Replace(answer, " ");
        cleaned = NamedDate().Replace(cleaned, " ");
        cleaned = Identifier().Replace(cleaned, " ");

        var ungrounded = new List<string>();
        var checkedCount = 0;

        foreach (Match match in AnswerNumber().Matches(cleaned))
        {
            var intPart = match.Groups["int"].Value;
            var fracPart = match.Groups["frac"].Value;
            var isPercent = match.Groups["pct"].Success;

            var text = intPart.Replace(",", string.Empty) + fracPart;
            if (!decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                continue;
            }

            if (ShouldSkip(intPart, fracPart, isPercent, value))
            {
                continue;
            }

            checkedCount++;
            var decimals = fracPart.Length > 0 ? fracPart.Length - 1 : 0;
            if (!corpus.Any(c => Matches(c, value, decimals)))
            {
                ungrounded.Add(match.Value.Trim());
            }
        }

        return new GroundingResult(ungrounded.Count == 0, ungrounded, checkedCount);
    }

    private static bool ShouldSkip(string intPart, string fracPart, bool isPercent, decimal value)
    {
        if (isPercent || fracPart.Length > 0)
        {
            return false;
        }

        // Small counts ("2 suppliers", "1 action").
        if (value <= 10)
        {
            return true;
        }

        // Bare years.
        return !intPart.Contains(',') && intPart.Length == 4 && value is >= 2000 and <= 2100;
    }

    private static bool Matches(decimal source, decimal figure, int decimals)
    {
        if (decimals > 10)
        {
            decimals = 10;
        }

        if (Math.Round(source, decimals, MidpointRounding.AwayFromZero) == figure)
        {
            return true;
        }

        // A ratio such as 1.15 quoted as 115%.
        return Math.Abs(source) < 1_000_000m
            && Math.Round(source * 100, decimals, MidpointRounding.AwayFromZero) == figure;
    }
}
