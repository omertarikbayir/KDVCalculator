using KDVCalculator.Models;

namespace KDVCalculator.Services;

/// <summary>
/// Core KDV calculation engine following Turkish Revenue Administration (GIB) rules.
/// Thread-safe, pure calculation logic.
/// </summary>
public class KdvCalculatorService
{
    private static readonly HashSet<int> ValidRates = new() { 1, 8, 18, 20 };

    /// <summary>
    /// Calculates the complete declaration and applies GIB validations.
    /// </summary>
    public KdvDeclaration Calculate(KdvDeclaration declaration)
    {
        if (!IsValidTaxNumber(declaration.TaxNumber))
            throw new ArgumentException("Geçersiz vergi numarası (VKN/TCKN).");

        foreach (var sale in declaration.Sales)
        {
            if (!ValidRates.Contains(sale.KdvRate))
                throw new ArgumentException($"Geçersiz KDV oranı: {sale.KdvRate}%");
        }

        foreach (var purchase in declaration.Purchases)
        {
            if (!ValidRates.Contains(purchase.KdvRate))
                throw new ArgumentException($"Geçersiz KDV oranı: {purchase.KdvRate}%");
        }

        declaration.TotalKdvPayable = declaration.Sales.Sum(s => s.KdvAmount);
        declaration.TotalKdvReceivable = declaration.Purchases.Sum(p => p.KdvAmount);
        declaration.NetKdv = declaration.TotalKdvPayable - declaration.TotalKdvReceivable;

        return declaration;
    }

    private static bool IsValidTaxNumber(string taxNumber)
    {
        return taxNumber.Length is 10 or 11 && taxNumber.All(char.IsDigit);
    }
}