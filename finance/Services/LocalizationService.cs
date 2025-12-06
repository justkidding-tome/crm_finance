using System.Globalization;

namespace finance.Services;

public interface ILocalizationService
{
    string GetString(string key);
    CultureInfo CurrentCulture { get; set; }
    event Action OnLocaleChanged;
}

public class LocalizationService : ILocalizationService
{
    private CultureInfo _currentCulture = new("en-US");
    public event Action OnLocaleChanged;

    public CultureInfo CurrentCulture
    {
        get => _currentCulture;
        set
        {
            if (_currentCulture != value)
            {
                _currentCulture = value;
                OnLocaleChanged?.Invoke();
            }
        }
    }

    private readonly Dictionary<string, Dictionary<string, string>> _translations = new()
    {
        {
            "en-US", new Dictionary<string, string>
            {
                { "Dashboard.Title", "Financial Dashboard" },
                { "Dashboard.LastUpdated", "Last updated" },
                { "KPI.TotalRevenue", "Total Revenue" },
                { "KPI.ActiveLoans", "Active Loans" },
                { "KPI.OverdueAccounts", "Overdue Accounts" },
                { "KPI.TotalCustomers", "Total Customers" },
                { "KPI.Increase", "increase" },
                { "KPI.NewThisWeek", "new this week" },
                { "KPI.RequireAttention", "require attention" },
                { "KPI.NewThisQuarter", "new this quarter" },
                { "Charts.RevenueTrend", "Revenue Trend" },
                { "Charts.ThisWeek", "This Week" },
                { "Charts.ThisMonth", "This Month" },
                { "Charts.ThisQuarter", "This Quarter" },
                { "Charts.ThisYear", "This Year" },
                { "Common.Loading", "Loading..." },
            }
        },
        {
            "es-ES", new Dictionary<string, string>
            {
                { "Dashboard.Title", "Panel de Control Financiero" },
                { "Dashboard.LastUpdated", "Última actualización" },
                { "KPI.TotalRevenue", "Ingresos Totales" },
                { "KPI.ActiveLoans", "Préstamos Activos" },
                { "KPI.OverdueAccounts", "Cuentas Vencidas" },
                { "KPI.TotalCustomers", "Clientes Totales" },
                { "KPI.Increase", "aumento" },
                { "KPI.NewThisWeek", "nuevos esta semana" },
                { "KPI.RequireAttention", "requieren atención" },
                { "KPI.NewThisQuarter", "nuevos este trimestre" },
                { "Charts.RevenueTrend", "Tendencia de Ingresos" },
                { "Charts.ThisWeek", "Esta Semana" },
                { "Charts.ThisMonth", "Este Mes" },
                { "Charts.ThisQuarter", "Este Trimestre" },
                { "Charts.ThisYear", "Este Año" },
                { "Common.Loading", "Cargando..." },
            }
        },
        {
            "fr-FR", new Dictionary<string, string>
            {
                { "Dashboard.Title", "Tableau de Bord Financier" },
                { "Dashboard.LastUpdated", "Dernière mise à jour" },
                { "KPI.TotalRevenue", "Revenu Total" },
                { "KPI.ActiveLoans", "Prêts Actifs" },
                { "KPI.OverdueAccounts", "Comptes en Retard" },
                { "KPI.TotalCustomers", "Clients Totaux" },
                { "KPI.Increase", "augmentation" },
                { "KPI.NewThisWeek", "nouveaux cette semaine" },
                { "KPI.RequireAttention", "nécessitent une attention" },
                { "KPI.NewThisQuarter", "nouveaux ce trimestre" },
                { "Charts.RevenueTrend", "Tendance des Revenus" },
                { "Charts.ThisWeek", "Cette Semaine" },
                { "Charts.ThisMonth", "Ce Mois" },
                { "Charts.ThisQuarter", "Ce Trimestre" },
                { "Charts.ThisYear", "Cette Année" },
                { "Common.Loading", "Chargement..." },
            }
        },
        {
            "tl-PH", new Dictionary<string, string>
            {
                { "Dashboard.Title", "Financial Dashboard" },
                { "Dashboard.LastUpdated", "Huling update" },
                { "KPI.TotalRevenue", "Kabuuang Kita" },
                { "KPI.ActiveLoans", "Aktibong Pautang" },
                { "KPI.OverdueAccounts", "Lampas na Konti" },
                { "KPI.TotalCustomers", "Kabuuang Customers" },
                { "KPI.Increase", "pagtaas" },
                { "KPI.NewThisWeek", "bago ngayong linggo" },
                { "KPI.RequireAttention", "nangangailangan ng atensyon" },
                { "KPI.NewThisQuarter", "bago sa quarter na ito" },
                { "Charts.RevenueTrend", "Trend ng Kita" },
                { "Charts.ThisWeek", "Linggo na Ito" },
                { "Charts.ThisMonth", "Buwan na Ito" },
                { "Charts.ThisQuarter", "Quarter na Ito" },
                { "Charts.ThisYear", "Taon na Ito" },
                { "Common.Loading", "Nag-load..." },
            }
        }
    };

    public string GetString(string key)
    {
        var cultureName = _currentCulture.Name;
        if (_translations.TryGetValue(cultureName, out var cultureDictionary))
        {
            if (cultureDictionary.TryGetValue(key, out var value))
            {
                return value;
            }
        }

        if (_translations.TryGetValue("en-US", out var fallback))
        {
            return fallback.TryGetValue(key, out var fallbackValue) ? fallbackValue : key;
        }

        return key;
    }
}
