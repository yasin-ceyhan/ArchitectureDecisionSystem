
using ArchitectureDecisionSystem.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ArchitectureDecisionSystem.Services
{
    public class DecisionPdfService
    {
        public byte[] GeneratePdf(ArchitectureDecision decision)
        {
            ArgumentNullException.ThrowIfNull(decision);

            QuestPDF.Settings.License = LicenseType.Community;

            var alternatives = decision.Options?
                .Where(o => o.Id != decision.SelectedDecisionId)
                .ToList() ?? new List<DecisionOption>();

            // İlk oluşturulan karar
            // Details.cshtml ile aynı mantık kullanılıyor.
            var firstDecision = decision.Options?
                .OrderBy(o => o.Id)
                .FirstOrDefault();

            var histories = decision.DecisionHistories?
                .OrderByDescending(h => h.ChangedAt)
                .ThenByDescending(h => h.Id)
                .ToList() ?? new List<DecisionHistory>();

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);

                    // ADR LOGO FİLİGRANI
                    page.Background()
                        .AlignCenter()
                        .AlignMiddle()
                        .Rotate(-25)
                        .Column(watermark =>
                        {
                            watermark.Spacing(3);

                            watermark.Item()
                                .AlignCenter()
                                .Text("ADR")
                                .FontFamily("Lato")
                                .FontSize(115)
                                .Bold()
                                .FontColor("#F0F2F5");

                            watermark.Item()
                                .PaddingHorizontal(25)
                                .LineHorizontal(2)
                                .LineColor("#F0F2F5");

                            watermark.Item()
                                .AlignCenter()
                                .Text("Architecture Decision Record")
                                .FontFamily("Lato")
                                .FontSize(9)
                                .Bold()
                                .FontColor("#E9ECF0");
                        });

                    page.DefaultTextStyle(x => x
                        .FontFamily("Lato")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Darken4));

                    // ÜST BAŞLIK
                    page.Header().Column(header =>
                    {
                        header.Item().Row(row =>
                        {
                            row.RelativeItem(3).Column(left =>
                            {
                                left.Item()
                                    .Text("YAZILIM MİMARİ KARAR KAYIT SİSTEMİ")
                                    .FontSize(13)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken3);

                                left.Item()
                                    .PaddingTop(4)
                                    .Text($"KARAR NO: #{decision.Id}")
                                    .FontSize(9)
                                    .FontColor(Colors.Grey.Darken1);
                            });

                            row.RelativeItem(2).AlignRight().Column(right =>
                            {
                                right.Item().AlignRight().Text(text =>
                                {
                                    text.Span("Oluşturulma: ").Bold().FontSize(8);
                                    text.Span(decision.CreatedAt.ToString("dd.MM.yyyy HH:mm"))
                                        .FontSize(8);
                                });

                                right.Item().AlignRight().Text(text =>
                                {
                                    text.Span("Güncellenme: ").Bold().FontSize(8);
                                    text.Span(decision.UpdatedAt.ToString("dd.MM.yyyy HH:mm"))
                                        .FontSize(8);
                                });
                            });
                        });

                        header.Item()
                            .PaddingTop(12)
                            .LineHorizontal(1.5f)
                            .LineColor(Colors.Blue.Darken2);
                    });

                    // SAYFA İÇERİĞİ
                    page.Content().PaddingTop(15).Column(column =>
                    {
                        column.Spacing(13);

                        // 01 - KARAR BİLGİLERİ
                        column.Item().Element(container =>
                            SectionTitle(container, "01", "KARAR BİLGİLERİ"));

                        column.Item()
                            .Background(Colors.Grey.Lighten4)
                            .Border(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(14)
                            .Column(card =>
                            {
                                card.Spacing(8);

                                card.Item().Text("Karar Adı")
                                    .FontSize(9)
                                    .Bold()
                                    .FontColor(Colors.Grey.Darken1);

                                card.Item().Text(decision.Title)
                                    .FontSize(14)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken3);

                                card.Item().Text("Kategori")
                                    .FontSize(9)
                                    .Bold()
                                    .FontColor(Colors.Grey.Darken1);

                                card.Item().Text(decision.Category?.Name ?? "-")
                                    .FontSize(10)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken3);

                                card.Item().PaddingTop(5)
                                    .Text("Problem ve İhtiyaç")
                                    .Bold()
                                    .FontSize(10);

                                card.Item().Text(decision.ProblemAndNeed ?? "-")
                                    .FontSize(9)
                                    .LineHeight(1.4f);
                            });

                        // 02 - ALINAN KARAR
                        column.Item().Element(container =>
                            SectionTitle(container, "02", "ALINAN KARAR"));

                        column.Item()
                            .Background(Colors.Green.Lighten5)
                            .Border(1)
                            .BorderColor(Colors.Green.Lighten2)
                            .Padding(14)
                            .Column(card =>
                            {
                                card.Spacing(7);

                                card.Item().Text(
                                    decision.SelectedDecision?.Name ?? "-")
                                    .FontSize(13)
                                    .Bold()
                                    .FontColor(Colors.Green.Darken3);

                                card.Item().Text("Güncel Karar Açıklaması")
                                    .Bold()
                                    .FontSize(9);

                                card.Item().Text(
                                    decision.SelectedDecision?.CurrentDescription ?? "-")
                                    .FontSize(9)
                                    .LineHeight(1.4f);
                            });

                        // 03 - DEĞERLENDİRİLEN ALTERNATİFLER
                        column.Item().Element(container =>
                            SectionTitle(container, "03",
                                "DEĞERLENDİRİLEN ALTERNATİFLER"));

                        if (alternatives.Any())
                        {
                            column.Item()
                                .Border(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .PaddingHorizontal(12)
                                .PaddingVertical(5)
                                .Column(list =>
                                {
                                    list.Spacing(0);

                                    for (int i = 0; i < alternatives.Count; i++)
                                    {
                                        var alternative = alternatives[i];
                                        bool isLast = i == alternatives.Count - 1;

                                        list.Item().ShowEntire().Element(item =>
                                        {
                                            var contentContainer = item;

                                            if (!isLast)
                                            {
                                                contentContainer = item
                                                    .BorderBottom(1)
                                                    .BorderColor(Colors.Grey.Lighten2);
                                            }

                                            contentContainer.PaddingVertical(9)
                                                .Row(row =>
                                                {
                                                    row.ConstantItem(22)
                                                        .Text("•")
                                                        .FontSize(13)
                                                        .Bold()
                                                        .FontColor(Colors.Blue.Darken2);

                                                    row.RelativeItem().Column(content =>
                                                    {
                                                        content.Spacing(4);

                                                        content.Item()
                                                            .Text(alternative.Name)
                                                            .Bold()
                                                            .FontSize(10);

                                                        if (!string.IsNullOrWhiteSpace(
                                                            alternative.CurrentDescription))
                                                        {
                                                            content.Item()
                                                                .Text(alternative.CurrentDescription)
                                                                .FontSize(9)
                                                                .LineHeight(1.3f)
                                                                .FontColor(Colors.Grey.Darken2);
                                                        }
                                                    });
                                                });
                                        });
                                    }
                                });
                        }
                        else
                        {
                            column.Item().Text(
                                "Değerlendirilen alternatif bulunmamaktadır.")
                                .Italic()
                                .FontColor(Colors.Grey.Darken1);
                        }

                        // 04 - KARAR DEĞİŞİKLİK GEÇMİŞİ
                        column.Item().Element(container =>
                            SectionTitle(container, "04",
                                "KARAR DEĞİŞİKLİK GEÇMİŞİ"));

                        if (histories.Any())
                        {
                            for (int i = 0; i < histories.Count; i++)
                            {
                                var history = histories[i];

                                string previousName =
                                    history.PreviousDecisionOption?.Name ?? "-";

                                string previousDescription =
                                    history.PreviousDescription ?? "-";

                                string newName =
                                    history.NewDecisionOption?.Name ?? "-";

                                string newDescription =
                                    history.NewDescription ?? "-";

                                column.Item().ShowEntire()
                                    .Background(Colors.Grey.Lighten4)
                                    .Border(1)
                                    .BorderColor(Colors.Grey.Lighten2)
                                    .Padding(12)
                                    .Column(card =>
                                    {
                                        card.Spacing(7);

                                        card.Item().Row(row =>
                                        {
                                            row.RelativeItem().Text(
                                                $"Değişiklik {histories.Count - i}")
                                                .Bold()
                                                .FontColor(Colors.Blue.Darken3);

                                            row.AutoItem().Text(
                                                history.ChangedAt.ToString("dd.MM.yyyy HH:mm"))
                                                .FontSize(8)
                                                .FontColor(Colors.Grey.Darken1);
                                        });

                                        card.Item().Row(row =>
                                        {
                                            row.ConstantItem(75).Text("Önceki Karar")
                                                .Bold()
                                                .FontSize(9);

                                            row.RelativeItem().Text(previousName)
                                                .FontSize(9);
                                        });

                                        card.Item().Row(row =>
                                        {
                                            row.ConstantItem(75).Text("Yeni Karar")
                                                .Bold()
                                                .FontSize(9);

                                            row.RelativeItem().Text(newName)
                                                .FontSize(9)
                                                .FontColor(Colors.Green.Darken3)
                                                .Bold();
                                        });

                                        card.Item().Text("Önceki Kararın Açıklaması")
                                            .Bold()
                                            .FontSize(9);

                                        card.Item().Text(previousDescription)
                                            .FontSize(9)
                                            .LineHeight(1.3f);

                                        card.Item().Text("Yeni Kararın Açıklaması")
                                            .Bold()
                                            .FontSize(9);

                                        card.Item().Text(newDescription)
                                            .FontSize(9)
                                            .LineHeight(1.3f);
                                    });
                            }
                        }
                        else
                        {
                            column.Item().Text(
                                "Henüz karar değişikliği yapılmamıştır.")
                                .Italic()
                                .FontColor(Colors.Grey.Darken1);
                        }

                        // İLK OLUŞTURULAN KARAR
                        // Karar geçmişi olsa da olmasa da gösterilir.
                        // Details.cshtml ile aynı veri kaynağı kullanılır.
                        if (firstDecision != null)
                        {
                            column.Item().ShowEntire()
                                .Background(Colors.Blue.Lighten5)
                                .Border(1)
                                .BorderColor(Colors.Blue.Lighten2)
                                .Padding(12)
                                .Column(card =>
                                {
                                    card.Spacing(6);

                                    card.Item().Row(row =>
                                    {
                                        row.RelativeItem().Text("İlk Alınan Karar")
                                            .Bold()
                                            .FontColor(Colors.Blue.Darken3);

                                        row.AutoItem().Text(
                                            decision.CreatedAt.ToString("dd.MM.yyyy HH:mm"))
                                            .FontSize(8)
                                            .FontColor(Colors.Grey.Darken1);
                                    });

                                    card.Item().Text(firstDecision.Name ?? "-")
                                        .Bold()
                                        .FontSize(10);

                                    card.Item().Text(
                                        firstDecision.InitialDescription ?? "-")
                                        .FontSize(9)
                                        .LineHeight(1.3f);
                                });
                        }
                    });

                    // ALT BİLGİ
                    page.Footer().Column(footer =>
                    {
                        footer.Item()
                            .LineHorizontal(1)
                            .LineColor(Colors.Grey.Lighten1);

                        footer.Item()
                            .PaddingTop(8)
                            .AlignCenter()
                            .Text(text =>
                            {
                                text.Span(
                                    "Yazılım Mimari Karar Kayıt Sistemi  •  Sayfa ")
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Darken1);

                                text.CurrentPageNumber()
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Darken1);

                                text.Span(" / ")
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Darken1);

                                text.TotalPages()
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Darken1);
                            });
                    });
                });
            }).GeneratePdf();
        }

        private static void SectionTitle(
            IContainer container,
            string number,
            string title)
        {
            container.Row(row =>
            {
                row.ConstantItem(32)
                    .Background(Colors.Blue.Darken3)
                    .PaddingVertical(5)
                    .AlignCenter()
                    .AlignMiddle()
                    .Text(number)
                    .FontSize(10)
                    .Bold()
                    .FontColor(Colors.White);

                row.RelativeItem()
                    .PaddingLeft(9)
                    .AlignMiddle()
                    .Text(title)
                    .FontSize(11)
                    .Bold()
                    .FontColor(Colors.Blue.Darken3);
            });
        }
    }
}
