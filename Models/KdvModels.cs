using System.ComponentModel.DataAnnotations;

namespace KDVCalculator.Models;

/// <summary>
/// Represents a KDV declaration entry compliant with GIB standards.
/// </summary>
public class KdvDeclaration
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime DeclarationDate { get; set; } = DateTime.UtcNow;
    public string TaxpayerName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty; // 10 or 11 digits VKN/TCKN

    public List<SaleEntry> Sales { get; set; } = new();
    public List<PurchaseEntry> Purchases { get; set; } = new();

    public decimal TotalKdvPayable { get; set; }
    public decimal TotalKdvReceivable { get; set; }
    public decimal NetKdv { get; set; }
}

/// <summary>
/// Sales line item with KDV rate validation.
/// </summary>
public class SaleEntry
{
    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    [Range(1, 20)]
    public int KdvRate { get; set; } // 1%, 8%, 18%, 20% etc.

    public decimal KdvAmount => Math.Round(Amount * KdvRate / 100, 2);
}

/// <summary>
/// Purchase line item.
/// </summary>
public class PurchaseEntry
{
    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    [Range(1, 20)]
    public int KdvRate { get; set; }

    public decimal KdvAmount => Math.Round(Amount * KdvRate / 100, 2);
}