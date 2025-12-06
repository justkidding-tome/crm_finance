# Peso Sign Quick Reference Guide

## ???? Philippine Peso (?) Currency Format

### Standard Format
```csharp
?@value.ToString("N2")
```

### Examples in Code

#### Home Page (Dashboard)
```csharp
<div class="metric-chart-value">?85,420</div>
<div class="stat-value">?3,559</div>
```

#### Loan Management
```csharp
<strong>?@application.Amount.ToString("N2")</strong>
<td data-label="Income">?@application.Income.ToString("N2")</td>
```

#### Payment Tracking
```csharp
<td data-label="Loan Amount">?@loanAmount.ToString("N2")</td>
<td data-label="Amount Paid" class="amount-success">?@paidAmount.ToString("N2")</td>
<td data-label="Remaining Balance" class="amount-danger">?@remaining.ToString("N2")</td>
```

#### Revenue & Overdue
```csharp
<td class="amount">@customer.TotalLoaned</td>  // ?45,000
<td class="amount">@customer.Outstanding</td>  // ?15,000
```

#### Customer Management
```csharp
<div class="payment-details-small">
    Total: ?@customerPayments.Sum(p => p.Amount).ToString("N2")
</div>
<p><strong>Annual Salary:</strong> ?@(customerToView.AnnualSalary.ToString("N2"))</p>
<p><strong>Monthly Allowance:</strong> ?@(customerToView.Allowance.ToString("N2"))</p>
```

---

## ?? Checklist for New Currency Fields

When adding new currency-related fields, ensure:

1. ? Use the peso sign (?) prefix
2. ? Format with `.ToString("N2")` for 2 decimal places
3. ? Do NOT use `.ToString("C")` (locale-dependent)
4. ? Use format: `?@value.ToString("N2")`
5. ? Apply to all monetary displays (salary, payments, amounts, etc.)

---

## ?? Display Variations

### Full Amount
```
?1,234.56
```

### Short Form (Thousands)
```
?12.4K
?85.2K
```

### No Decimal (Round Numbers)
```
?1,500  (still use .ToString("N2"))
?45,000 (still use .ToString("N2"))
```

---

## ?? Pages with Peso Signs

| Page | Currency Fields |
|------|-----------------|
| **Home.razor** | Dashboard metrics, Average Loan Amount |
| **Loan.razor** | Loan Amount, Income |
| **PaymentTracking.razor** | Loan Amount, Amount Paid, Remaining Balance, Payment Amount |
| **RevenueOverdue.razor** | Total Loaned, Total Paid, Outstanding |
| **Customer.razor** | Annual Salary, Monthly Rate, Allowance, Payment Total |

---

## ?? Implementation Tips

### DO ?
```csharp
// Correct - Explicitly show peso sign
?@amount.ToString("N2")

// Correct - Short form with peso
?12.4K

// Correct - Hardcoded values
Total: ?85,420
```

### DON'T ?
```csharp
// Incorrect - Locale-dependent
@amount.ToString("C")

// Incorrect - Without peso sign
@amount.ToString("N2")

// Incorrect - Without sign prefix
Amount: 85,420
```

---

## ?? Building & Testing

Build command:
```bash
dotnet build
```

Expected result: ? **Build successful**

All peso signs will display correctly in:
- Development mode
- Production builds
- PDF exports
- Print previews

---

## ?? Questions?

Refer to:
- **Full Documentation:** `PESO_SIGN_IMPLEMENTATION_SUMMARY.md`
- **This Guide:** `PESO_SIGN_QUICK_REFERENCE.md`
- **Specific Files:** Check individual component files listed above

