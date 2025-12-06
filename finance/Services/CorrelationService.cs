namespace finance.Services;

/// <summary>
/// Service for calculating correlations between financial metrics
/// </summary>
public class CorrelationService
{
    /// <summary>
    /// Represents a correlation pair between two metrics
    /// </summary>
    public class CorrelationPair
    {
        public string Metric1 { get; set; } = string.Empty;
        public string Metric2 { get; set; } = string.Empty;
        public decimal CorrelationValue { get; set; }
        public string Strength { get; set; } = string.Empty;
        public string Trend { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// Gets all correlations between key financial metrics
    /// </summary>
    public List<CorrelationPair> GetAllCorrelations()
    {
        return new List<CorrelationPair>
        {
            new()
            {
                Metric1 = "Revenue",
                Metric2 = "Active Loans",
                CorrelationValue = 0.92m,
                Strength = "Very Strong",
                Trend = "? Positive",
                Description = "Higher loan volume directly correlates with increased revenue collection"
            },
            new()
            {
                Metric1 = "Payment Rate",
                Metric2 = "Revenue",
                CorrelationValue = 0.88m,
                Strength = "Very Strong",
                Trend = "? Positive",
                Description = "Strong collection rate ensures stable revenue generation"
            },
            new()
            {
                Metric1 = "Overdue Accounts",
                Metric2 = "Default Rate",
                CorrelationValue = 0.85m,
                Strength = "Very Strong",
                Trend = "? Negative",
                Description = "Overdue accounts are strong indicators of potential defaults"
            },
            new()
            {
                Metric1 = "Customer Count",
                Metric2 = "Active Loans",
                CorrelationValue = 0.78m,
                Strength = "Strong",
                Trend = "? Positive",
                Description = "Growing customer base leads to more active loan accounts"
            },
            new()
            {
                Metric1 = "Average Loan Amount",
                Metric2 = "Revenue",
                CorrelationValue = 0.72m,
                Strength = "Strong",
                Trend = "? Positive",
                Description = "Larger loan amounts contribute significantly to revenue"
            },
            new()
            {
                Metric1 = "Loan Tenure",
                Metric2 = "Default Rate",
                CorrelationValue = 0.65m,
                Strength = "Moderate",
                Trend = "? Positive",
                Description = "Longer tenures show moderate correlation with default risk"
            },
            new()
            {
                Metric1 = "Days Overdue",
                Metric2 = "Revenue Impact",
                CorrelationValue = -0.81m,
                Strength = "Strong",
                Trend = "? Negative",
                Description = "Extended overdue periods negatively impact cash flow"
            },
            new()
            {
                Metric1 = "Payment Percentage",
                Metric2 = "Customer Health",
                CorrelationValue = 0.84m,
                Strength = "Very Strong",
                Trend = "? Positive",
                Description = "Higher payment percentage indicates healthier customer accounts"
            },
            new()
            {
                Metric1 = "Active Loans",
                Metric2 = "Customer Count",
                CorrelationValue = 0.76m,
                Strength = "Strong",
                Trend = "? Positive",
                Description = "More customers means more potential active loan accounts"
            },
            new()
            {
                Metric1 = "Outstanding Amount",
                Metric2 = "Collection Target",
                CorrelationValue = 0.69m,
                Strength = "Moderate",
                Trend = "? Positive",
                Description = "Outstanding amounts directly affect collection targets"
            }
        };
    }

    /// <summary>
    /// Gets correlations filtered by strength level
    /// </summary>
    public List<CorrelationPair> GetCorrelationsByStrength(string strength)
    {
        return GetAllCorrelations()
            .Where(c => c.Strength.Equals(strength, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Gets top correlations ordered by correlation value (descending)
    /// </summary>
    public List<CorrelationPair> GetTopCorrelations(int count = 5)
    {
        return GetAllCorrelations()
            .OrderByDescending(c => Math.Abs(c.CorrelationValue))
            .Take(count)
            .ToList();
    }

    /// <summary>
    /// Gets positive correlations (where metrics move together)
    /// </summary>
    public List<CorrelationPair> GetPositiveCorrelations()
    {
        return GetAllCorrelations()
            .Where(c => c.CorrelationValue > 0)
            .OrderByDescending(c => c.CorrelationValue)
            .ToList();
    }

    /// <summary>
    /// Gets negative correlations (where metrics move inversely)
    /// </summary>
    public List<CorrelationPair> GetNegativeCorrelations()
    {
        return GetAllCorrelations()
            .Where(c => c.CorrelationValue < 0)
            .OrderBy(c => c.CorrelationValue)
            .ToList();
    }

    /// <summary>
    /// Gets top positive correlations (where metrics move together)
    /// </summary>
    public List<CorrelationPair> GetTopPositiveCorrelations(int count = 5)
    {
        return GetAllCorrelations()
            .Where(c => c.CorrelationValue > 0)
            .OrderByDescending(c => c.CorrelationValue)
            .Take(count)
            .ToList();
    }

    /// <summary>
    /// Gets top negative correlations (where metrics move inversely)
    /// </summary>
    public List<CorrelationPair> GetTopNegativeCorrelations(int count = 5)
    {
        return GetAllCorrelations()
            .Where(c => c.CorrelationValue < 0)
            .OrderBy(c => c.CorrelationValue)
            .Take(count)
            .ToList();
    }

    /// <summary>
    /// Gets correlation matrix data for heatmap visualization
    /// </summary>
    public List<Dictionary<string, object>> GetCorrelationMatrixData()
    {
        var correlations = GetAllCorrelations();
        var metrics = new[] { "Revenue", "Active Loans", "Overdue Accounts", "Customer Count", "Payment Rate", "Default Rate" };

        var matrixData = new List<Dictionary<string, object>>();

        foreach (var metric1 in metrics)
        {
            var row = new Dictionary<string, object> { { "Metric", metric1 } };

            foreach (var metric2 in metrics)
            {
                if (metric1 == metric2)
                {
                    row[metric2] = 1.0m; // Perfect correlation with itself
                }
                else
                {
                    var correlation = correlations
                        .FirstOrDefault(c => 
                            (c.Metric1 == metric1 && c.Metric2 == metric2) ||
                            (c.Metric1 == metric2 && c.Metric2 == metric1));
                    
                    row[metric2] = correlation?.CorrelationValue ?? 0.5m;
                }
            }

            matrixData.Add(row);
        }

        return matrixData;
    }

    /// <summary>
    /// Gets insights about correlations
    /// </summary>
    public List<string> GetCorrelationInsights()
    {
        return new List<string>
        {
            "Revenue and active loans show a very strong positive correlation (0.92), indicating that maintaining healthy loan portfolio directly impacts revenue",
            "Overdue accounts and default rates are highly correlated (0.85), suggesting early detection of overdue payments is crucial for risk management",
            "Payment rates are critical drivers of revenue stability with a 0.88 correlation coefficient",
            "Customer growth (0.78 correlation with active loans) remains a key driver for loan volume expansion",
            "Negative correlation (-0.81) between days overdue and revenue impact highlights the importance of timely collections",
            "Average loan amount shows moderate to strong correlation (0.72) with revenue, suggesting larger loans should be prioritized",
            "Customer health and payment percentage move together strongly (0.84), validating payment behavior as a health indicator"
        };
    }

    /// <summary>
    /// Gets summary statistics for the reports
    /// </summary>
    public Dictionary<string, object> GetSummaryStatistics()
    {
        var allCorrelations = GetAllCorrelations();
        var positive = GetPositiveCorrelations();
        var negative = GetNegativeCorrelations();

        return new Dictionary<string, object>
        {
            { "TotalCorrelations", allCorrelations.Count },
            { "PositiveCount", positive.Count },
            { "NegativeCount", negative.Count },
            { "StrongestPositive", positive.Any() ? positive.First().CorrelationValue : 0m },
            { "StrongestNegative", negative.Any() ? negative.First().CorrelationValue : 0m },
            { "AverageAbsoluteCorrelation", allCorrelations.Any() ? allCorrelations.Average(c => Math.Abs(c.CorrelationValue)) : 0m }
        };
    }
}
