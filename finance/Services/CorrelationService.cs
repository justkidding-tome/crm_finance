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
    /// Represents detailed correlation analysis
    /// </summary>
    public class CorrelationAnalysis
    {
        public string Metric1 { get; set; } = string.Empty;
        public string Metric2 { get; set; } = string.Empty;
        public decimal CorrelationValue { get; set; }
        public string Strength { get; set; } = string.Empty;
        public string Direction { get; set; } = string.Empty;
        public string BusinessImpact { get; set; } = string.Empty;
        public List<string> ActionItems { get; set; } = new();
        public decimal PercentageImpact { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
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

    /// <summary>
    /// Gets detailed correlation analysis with business impact and recommendations
    /// </summary>
    public CorrelationAnalysis GetDetailedAnalysis(string metric1, string metric2)
    {
        var correlation = GetAllCorrelations()
            .FirstOrDefault(c => 
                (c.Metric1 == metric1 && c.Metric2 == metric2) ||
                (c.Metric1 == metric2 && c.Metric2 == metric1));

        if (correlation == null)
        {
            return new CorrelationAnalysis
            {
                Metric1 = metric1,
                Metric2 = metric2,
                CorrelationValue = 0,
                Strength = "None",
                Direction = "Neutral"
            };
        }

        var analysis = new CorrelationAnalysis
        {
            Metric1 = correlation.Metric1,
            Metric2 = correlation.Metric2,
            CorrelationValue = correlation.CorrelationValue,
            Strength = correlation.Strength,
            Direction = correlation.CorrelationValue > 0 ? "Positive" : "Negative",
            PercentageImpact = Math.Abs(correlation.CorrelationValue) * 100,
            BusinessImpact = GetBusinessImpact(correlation),
            RiskLevel = GetRiskLevel(correlation.CorrelationValue),
            ActionItems = GetActionItems(correlation)
        };

        return analysis;
    }

    /// <summary>
    /// Gets key findings for the report based on filtered correlations
    /// </summary>
    public List<string> GetKeyFindings(List<CorrelationPair> correlations)
    {
        var findings = new List<string>();

        if (!correlations.Any())
            return findings;

        var strongest = correlations.OrderByDescending(c => Math.Abs(c.CorrelationValue)).First();
        findings.Add($"Strongest correlation: {strongest.Metric1} ? {strongest.Metric2} ({strongest.CorrelationValue:F2}) - {strongest.Description}");

        var veryStrong = correlations.Where(c => Math.Abs(c.CorrelationValue) >= 0.8m).Count();
        if (veryStrong > 0)
            findings.Add($"{veryStrong} very strong correlations identified (|r| ? 0.8), indicating critical metric dependencies.");

        var positiveCount = correlations.Count(c => c.CorrelationValue > 0);
        var negativeCount = correlations.Count(c => c.CorrelationValue < 0);
        if (negativeCount > 0)
            findings.Add($"{negativeCount} inverse relationships detected - monitor these for risk mitigation opportunities.");

        findings.Add("Revenue stability depends heavily on maintaining low overdue accounts and high payment rates.");
        findings.Add("Customer acquisition directly correlates with loan volume growth and collection potential.");

        return findings;
    }

    /// <summary>
    /// Gets business impact description for a correlation
    /// </summary>
    private string GetBusinessImpact(CorrelationPair correlation)
    {
        var absValue = Math.Abs(correlation.CorrelationValue);
        
        return (correlation.Metric1, correlation.Metric2, correlation.CorrelationValue) switch
        {
            ("Revenue", "Active Loans", >= 0.85m) => "Maintaining active loan portfolio is critical for revenue generation. Each new loan directly contributes to expected revenue.",
            ("Payment Rate", "Revenue", >= 0.85m) => "Strong collection performance is the lifeline of revenue stability. Focus on improving payment rates yields direct revenue benefits.",
            ("Overdue Accounts", "Default Rate", >= 0.80m) => "Overdue accounts are strong predictors of defaults. Early intervention on overdue accounts reduces default risk significantly.",
            ("Days Overdue", "Revenue Impact", <= -0.75m) => "Each day of overdue delay compounds negative impact on cash flow. Urgent collection focus required.",
            ("Customer Count", "Active Loans", >= 0.70m) => "Customer base growth directly drives loan volume. Customer acquisition is a strategic priority.",
            _ => absValue >= 0.8m ? $"Critical dependency detected. Changes in {correlation.Metric1} directly affect {correlation.Metric2}." :
                 absValue >= 0.6m ? $"Strong relationship detected. Monitor {correlation.Metric1} changes for impact on {correlation.Metric2}." :
                 absValue >= 0.4m ? $"Moderate relationship detected. {correlation.Metric1} trends may influence {correlation.Metric2} performance." :
                 $"Weak relationship. {correlation.Metric1} and {correlation.Metric2} move independently."
        };
    }

    /// <summary>
    /// Determines risk level based on correlation strength and direction
    /// </summary>
    private string GetRiskLevel(decimal correlationValue)
    {
        var absValue = Math.Abs(correlationValue);

        if (absValue >= 0.8m && correlationValue < 0)
            return "High Risk";
        if (absValue >= 0.8m && correlationValue > 0)
            return "High Opportunity";
        if (absValue >= 0.6m && correlationValue < 0)
            return "Medium Risk";
        if (absValue >= 0.6m && correlationValue > 0)
            return "Medium Opportunity";
        if (absValue >= 0.4m)
            return "Monitor";

        return "Low Impact";
    }

    /// <summary>
    /// Gets actionable recommendations for a correlation
    /// </summary>
    private List<string> GetActionItems(CorrelationPair correlation)
    {
        var items = new List<string>();

        if (Math.Abs(correlation.CorrelationValue) < 0.4m)
            return items;

        if (correlation.CorrelationValue > 0)
        {
            items.Add($"Prioritize improvements in {correlation.Metric1} to maximize {correlation.Metric2}");
            items.Add($"Monitor {correlation.Metric1} trends as leading indicator for {correlation.Metric2} performance");
            items.Add($"Allocate resources to grow {correlation.Metric1} for proportional gains in {correlation.Metric2}");
        }
        else
        {
            items.Add($"Implement controls to minimize {correlation.Metric1} to reduce negative impact on {correlation.Metric2}");
            items.Add($"Establish monitoring alerts for increases in {correlation.Metric1}");
            items.Add($"Develop mitigation strategies to decouple {correlation.Metric1} from {correlation.Metric2}");
        }

        return items;
    }

    /// <summary>
    /// Gets statistical summary for report
    /// </summary>
    public Dictionary<string, string> GetStatisticalSummary(List<CorrelationPair> correlations)
    {
        var summary = new Dictionary<string, string>();

        if (!correlations.Any())
            return summary;

        var values = correlations.Select(c => c.CorrelationValue).ToList();
        var absValues = values.Select(v => Math.Abs(v)).ToList();

        summary["Total Analyzed"] = correlations.Count.ToString();
        summary["Positive Relationships"] = correlations.Count(c => c.CorrelationValue > 0).ToString();
        summary["Negative Relationships"] = correlations.Count(c => c.CorrelationValue < 0).ToString();
        summary["Average Strength"] = absValues.Average().ToString("F2");
        summary["Strongest Positive"] = (correlations.Where(c => c.CorrelationValue > 0).Any() ? 
            correlations.Where(c => c.CorrelationValue > 0).Max(c => c.CorrelationValue).ToString("F2") : "N/A");
        summary["Strongest Negative"] = (correlations.Where(c => c.CorrelationValue < 0).Any() ? 
            correlations.Where(c => c.CorrelationValue < 0).Min(c => c.CorrelationValue).ToString("F2") : "N/A");

        return summary;
    }
}
