namespace finance.Services;

/// <summary>
/// Service for managing dashboard data and operations
/// </summary>
public class DashboardService
{
    /// <summary>
    /// Gets the total revenue across all loans
    /// </summary>
    public decimal GetTotalRevenue() => 85420.50m;

    /// <summary>
    /// Gets the count of active loans
    /// </summary>
    public int GetActiveLoanCount() => 24;

    /// <summary>
    /// Gets the count of overdue accounts
    /// </summary>
    public int GetOverdueAccountCount() => 5;

    /// <summary>
    /// Gets the total customer count
    /// </summary>
    public int GetTotalCustomerCount() => 156;

    /// <summary>
    /// Gets revenue summary data grouped by customer
    /// </summary>
    public List<Dictionary<string, object>> GetRevenueSummary()
    {
        return new List<Dictionary<string, object>>
        {
            new() { { "CustomerName", "John Smith" }, { "TotalLoaned", "$50,000" }, { "TotalPaid", "$35,000" }, { "Outstanding", "$15,000" }, { "PaymentPercentage", 70 }, { "Status", "Active" } },
            new() { { "CustomerName", "Jane Doe" }, { "TotalLoaned", "$75,000" }, { "TotalPaid", "$60,000" }, { "Outstanding", "$15,000" }, { "PaymentPercentage", 80 }, { "Status", "Active" } },
            new() { { "CustomerName", "Bob Johnson" }, { "TotalLoaned", "$30,000" }, { "TotalPaid", "$30,000" }, { "Outstanding", "$0" }, { "PaymentPercentage", 100 }, { "Status", "Completed" } },
            new() { { "CustomerName", "Alice Williams" }, { "TotalLoaned", "$45,000" }, { "TotalPaid", "$15,000" }, { "Outstanding", "$30,000" }, { "PaymentPercentage", 33 }, { "Status", "At Risk" } },
            new() { { "CustomerName", "Charlie Brown" }, { "TotalLoaned", "$60,000" }, { "TotalPaid", "$45,000" }, { "Outstanding", "$15,000" }, { "PaymentPercentage", 75 }, { "Status", "Active" } },
        };
    }

    /// <summary>
    /// Gets overdue accounts summary
    /// </summary>
    public List<Dictionary<string, object>> GetOverdueAccounts()
    {
        return new List<Dictionary<string, object>>
        {
            new() { { "CustomerName", "Alice Williams" }, { "LoanAmount", "$45,000" }, { "Outstanding", "$30,000" }, { "DaysOverdue", 15 }, { "LastPayment", "2024-12-01" } },
            new() { { "CustomerName", "Tom Wilson" }, { "LoanAmount", "$35,000" }, { "Outstanding", "$22,000" }, { "DaysOverdue", 8 }, { "LastPayment", "2024-12-15" } },
            new() { { "CustomerName", "Emma Davis" }, { "LoanAmount", "$50,000" }, { "Outstanding", "$28,000" }, { "DaysOverdue", 22 }, { "LastPayment", "2024-11-20" } },
        };
    }

    /// <summary>
    /// Exports revenue summary to CSV format
    /// </summary>
    public string ExportRevenueSummaryToCSV()
    {
        var csvBuilder = new System.Text.StringBuilder();
        csvBuilder.AppendLine("REVENUE SUMMARY");
        csvBuilder.AppendLine("Customer Name,Total Loaned,Total Paid,Outstanding,Payment %,Status");

        var data = GetRevenueSummary();
        foreach (var row in data)
        {
            csvBuilder.AppendLine($"{row["CustomerName"]},{row["TotalLoaned"]},{row["TotalPaid"]},{row["Outstanding"]},{row["PaymentPercentage"]},{row["Status"]}");
        }

        return csvBuilder.ToString();
    }

    /// <summary>
    /// Exports overdue accounts to CSV format
    /// </summary>
    public string ExportOverdueAccountsToCSV()
    {
        var csvBuilder = new System.Text.StringBuilder();
        csvBuilder.AppendLine("OVERDUE ACCOUNTS");
        csvBuilder.AppendLine("Customer Name,Loan Amount,Outstanding,Days Overdue,Last Payment");

        var data = GetOverdueAccounts();
        foreach (var row in data)
        {
            csvBuilder.AppendLine($"{row["CustomerName"]},{row["LoanAmount"]},{row["Outstanding"]},{row["DaysOverdue"]},{row["LastPayment"]}");
        }

        return csvBuilder.ToString();
    }

    /// <summary>
    /// Gets revenue trend data for chart visualization
    /// </summary>
    public List<Dictionary<string, object>> GetRevenueTrendData(string period = "month")
    {
        return new List<Dictionary<string, object>>
        {
            new() { { "Label", "Mon" }, { "Value", 5200 } },
            new() { { "Label", "Tue" }, { "Value", 6800 } },
            new() { { "Label", "Wed" }, { "Value", 7200 } },
            new() { { "Label", "Thu" }, { "Value", 8100 } },
            new() { { "Label", "Fri" }, { "Value", 9500 } },
            new() { { "Label", "Sat" }, { "Value", 8600 } },
            new() { { "Label", "Sun" }, { "Value", 7200 } },
        };
    }

    /// <summary>
    /// Gets payment status statistics
    /// </summary>
    public Dictionary<string, decimal> GetPaymentStatusStats()
    {
        return new Dictionary<string, decimal>
        {
            { "Completed", 72m },
            { "Pending", 18m },
            { "Overdue", 10m }
        };
    }
}
