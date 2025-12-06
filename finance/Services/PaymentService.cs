namespace finance.Services;

/// <summary>
/// Service for managing payment data and operations
/// </summary>
public class PaymentService
{
    private List<PaymentRecord> payments = new List<PaymentRecord>();
    private Dictionary<string, decimal> customerLoans = new Dictionary<string, decimal>();

    public class PaymentRecord
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public string AdminName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public PaymentService()
    {
        InitializeSampleData();
    }

    private void InitializeSampleData()
    {
        // Initialize customer loans
        customerLoans.Add("Juan Tamad", 1500.00m);
        customerLoans.Add("Maria Makiling", 2000.00m);
        customerLoans.Add("Pedro Penduko", 3000.00m);
        customerLoans.Add("Darna D. Darna", 1200.00m);
        customerLoans.Add("Cardo Dalisay", 2500.00m);
        customerLoans.Add("Lola Nidora", 1800.00m);
        customerLoans.Add("Pepito Manaloto", 2200.00m);
        customerLoans.Add("ZsaZsa Padilla", 1600.00m);
        customerLoans.Add("Mang Kepweng", 2100.00m);
        customerLoans.Add("Inday Badiday", 1900.00m);

        payments.Add(new PaymentRecord
        {
            Id = 1,
            CustomerName = "Juan Tamad",
            Date = DateTime.Now.AddDays(-5),
            Amount = 150.75m,
            Method = "GCash",
            Reference = "GC-789123",
            Status = "Completed",
            AdminName = "Maria Santos",
            Description = "Monthly loan payment"
        });

        payments.Add(new PaymentRecord
        {
            Id = 2,
            CustomerName = "Maria Makiling",
            Date = DateTime.Now.AddDays(-2),
            Amount = 89.99m,
            Method = "Bank Transfer",
            Reference = "BT-456789",
            Status = "Pending",
            AdminName = "Juan Dela Cruz",
            Description = "Installment payment"
        });

        payments.Add(new PaymentRecord
        {
            Id = 3,
            CustomerName = "Pedro Penduko",
            Date = DateTime.Now.AddDays(-1),
            Amount = 299.99m,
            Method = "Credit Card",
            Reference = "CC-321654",
            Status = "Completed",
            AdminName = "Maria Santos",
            Description = "Full payment"
        });
    }

    /// <summary>
    /// Gets all payments
    /// </summary>
    public List<PaymentRecord> GetAllPayments() => new List<PaymentRecord>(payments);

    /// <summary>
    /// Gets payments for a specific customer
    /// </summary>
    public List<PaymentRecord> GetPaymentsByCustomer(string customerName) =>
        payments.Where(p => p.CustomerName == customerName).ToList();

    /// <summary>
    /// Adds a new payment record
    /// </summary>
    public PaymentRecord AddPayment(string customerName, decimal amount, string method, 
        string reference, string status, string adminName, string description = "")
    {
        var payment = new PaymentRecord
        {
            Id = payments.Count > 0 ? payments.Max(p => p.Id) + 1 : 1,
            CustomerName = customerName,
            Date = DateTime.Now,
            Amount = amount,
            Method = method,
            Reference = reference,
            Status = status,
            AdminName = adminName,
            Description = description
        };

        payments.Add(payment);
        return payment;
    }

    /// <summary>
    /// Gets payment statistics
    /// </summary>
    public Dictionary<string, int> GetPaymentStats()
    {
        return new Dictionary<string, int>
        {
            { "Active", payments.Count(p => p.Status == "Active") },
            { "Completed", payments.Count(p => p.Status == "Completed") },
            { "Pending", payments.Count(p => p.Status == "Pending") },
            { "Failed", payments.Count(p => p.Status == "Failed") }
        };
    }

    /// <summary>
    /// Gets total payment amount for a customer
    /// </summary>
    public decimal GetCustomerTotalPayments(string customerName) =>
        payments.Where(p => p.CustomerName == customerName).Sum(p => p.Amount);

    /// <summary>
    /// Gets loan amount for a customer
    /// </summary>
    public decimal GetCustomerLoanAmount(string customerName)
    {
        if (customerLoans == null)
        {
            customerLoans = new Dictionary<string, decimal>();
            InitializeSampleData();
        }
        return customerLoans.ContainsKey(customerName) ? customerLoans[customerName] : 0m;
    }

    /// <summary>
    /// Gets remaining balance for a customer
    /// </summary>
    public decimal GetCustomerRemainingBalance(string customerName)
    {
        decimal loanAmount = GetCustomerLoanAmount(customerName);
        decimal paidAmount = GetCustomerTotalPayments(customerName);
        return Math.Max(loanAmount - paidAmount, 0);
    }

    /// <summary>
    /// Gets loan status for a customer
    /// </summary>
    public string GetCustomerLoanStatus(string customerName)
    {
        decimal remaining = GetCustomerRemainingBalance(customerName);
        if (remaining == 0) return "Fully Paid";
        if (remaining == GetCustomerLoanAmount(customerName)) return "Not Started";
        return "In Progress";
    }

    /// <summary>
    /// Gets all customer loans
    /// </summary>
    public Dictionary<string, decimal> GetAllCustomerLoans()
    {
        if (customerLoans == null)
        {
            customerLoans = new Dictionary<string, decimal>();
            InitializeSampleData();
        }
        return new Dictionary<string, decimal>(customerLoans);
    }

    /// <summary>
    /// Gets all unique customer names that have payments
    /// </summary>
    public List<string> GetAllCustomerNames() =>
        payments.Select(p => p.CustomerName).Distinct().OrderBy(c => c).ToList();
}
