using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using KDVCalculator.Models;

namespace KDVCalculator.Services;

/// <summary>
/// Generates official-looking KDV declaration PDF with Turkish localization.
/// Uses QuestPDF for high-quality output.
/// </summary>
public class PdfExportService
{
    public byte[] GeneratePdf(KdvDeclaration declaration)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(50);
                page.Header().Text("KDV BEYANNAMESİ - GİB STANDARTLARI").FontSize(20).Bold().AlignCenter();
                page.Content().Column(col =>
                {
                    col.Item().Text($"Mükellef: {declaration.TaxpayerName}");
                    col.Item().Text($"Vergi No: {declaration.TaxNumber}");
                    col.Item().Text($"Tarih: {declaration.DeclarationDate:dd.MM.yyyy}");
                    col.Item().LineHorizontal(1);

                    col.Item().Text("Satışlar").FontSize(14).Bold();
                    foreach (var sale in declaration.Sales)
                        col.Item().Text($"- Tutar: {sale.Amount:N2} TL | KDV (%{sale.KdvRate}): {sale.KdvAmount:N2} TL");

                    col.Item().Text("Alımlar").FontSize(14).Bold();
                    foreach (var purchase in declaration.Purchases)
                        col.Item().Text($"- Tutar: {purchase.Amount:N2} TL | KDV (%{purchase.KdvRate}): {purchase.KdvAmount:N2} TL");

                    col.Item().LineHorizontal(1);
                    col.Item().Text($"Toplam Ödenecek KDV: {declaration.TotalKdvPayable:N2} TL").Bold();
                    col.Item().Text($"Toplam İndirilecek KDV: {declaration.TotalKdvReceivable:N2} TL");
                    col.Item().Text($"Net KDV: {declaration.NetKdv:N2} TL").FontSize(16).Bold().FontColor(declaration.NetKdv >= 0 ? "#CC0000" : "#008800");
                });
                page.Footer().Text("Bu belge GİB standartlarına uygun olarak otomatik üretilmiştir. - KDVCalculator v1.0");
            });
        });

        return document.GeneratePdf();
    }
}