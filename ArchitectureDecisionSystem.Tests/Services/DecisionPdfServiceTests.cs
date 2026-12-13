
using System.Text;
using ArchitectureDecisionSystem.Models;
using ArchitectureDecisionSystem.Services;
using Xunit;

namespace ArchitectureDecisionSystem.Tests.Services
{
    public class DecisionPdfServiceTests
    {
        private readonly DecisionPdfService _service = new();

        private static ArchitectureDecision CreateDecision()
        {
            return new ArchitectureDecision
            {
                Id = 1,
                Title = "Veritabanı Teknolojisi Seçimi",
                Category = new Category
                {
                    Name = "Veritabanı"
                },
                ProblemAndNeed = "Proje için uygun veritabanı seçilmelidir.",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Options = new List<DecisionOption>(),
                DecisionHistories = new List<DecisionHistory>()
            };
        }

        private static void AssertValidPdf(byte[] pdf)
        {
            Assert.NotNull(pdf);
            Assert.True(pdf.Length > 4);
            Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));
        }

        // T-01: Geçerli karar kaydı
        [Fact]
        public void GeneratePdf_GecerliKarar_PdfOlusturmalidir()
        {
            var decision = CreateDecision();

            var pdf = _service.GeneratePdf(decision);

            AssertValidPdf(pdf);
        }

        // T-02: Null karar nesnesi
        [Fact]
        public void GeneratePdf_NullKarar_ArgumentNullExceptionFirlatmalidir()
        {
            var exception = Assert.Throws<ArgumentNullException>(
                () => _service.GeneratePdf(null!));

            Assert.Equal("decision", exception.ParamName);
        }
    }
}
