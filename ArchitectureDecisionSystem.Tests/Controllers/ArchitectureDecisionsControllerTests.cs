
using ArchitectureDecisionSystem.Controllers;
using ArchitectureDecisionSystem.Models;
using ArchitectureDecisionSystem.Services;
using ArchitectureDecisionSystem.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ArchitectureDecisionSystem.Tests.Controllers
{
    public class ArchitectureDecisionsControllerTests : IDisposable
    {
        private readonly ControllerTestHelper _helper;
        private readonly ArchitectureDecisionsController _controller;

        public ArchitectureDecisionsControllerTests()
        {
            _helper = new ControllerTestHelper();

            _controller = new ArchitectureDecisionsController(
                _helper.Context,
                new DecisionPdfService());

            ControllerTestHelper.ConfigureController(_controller);
        }

        private async Task<Category> CreateCategory()
        {
            var category = new Category
            {
                Name = "Veritabanı"
            };

            _helper.Context.Categories.Add(category);
            await _helper.Context.SaveChangesAsync();

            return category;
        }

        private async Task<ArchitectureDecision> CreateDecision(Category category)
        {
            var decision = new ArchitectureDecision
            {
                Title = "Veritabanı Teknolojisi Seçimi",
                CategoryId = category.Id,
                Category = category,
                ProblemAndNeed = "Proje için uygun veritabanı seçilmelidir."
            };

            _helper.Context.ArchitectureDecisions.Add(decision);
            await _helper.Context.SaveChangesAsync();

            var selectedOption = new DecisionOption
            {
                ArchitectureDecisionId = decision.Id,
                ArchitectureDecision = decision,
                Name = "SQL Server",
                InitialDescription = "İlk açıklama",
                CurrentDescription = "Güncel açıklama"
            };

            _helper.Context.DecisionOptions.Add(selectedOption);
            await _helper.Context.SaveChangesAsync();

            decision.SelectedDecisionId = selectedOption.Id;
            await _helper.Context.SaveChangesAsync();

            return decision;
        }


        [Fact]
        public async Task Index_KararlarListelenmelidir()
        {
            var category = await CreateCategory();
            await CreateDecision(category);

            var result = await _controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var decisions = Assert.IsAssignableFrom<
                IEnumerable<ArchitectureDecision>>(viewResult.Model);

            Assert.Single(decisions);
        }

        [Fact]
        public async Task Index_KararlarGuncellenmeTarihineGoreSiralanmalidir()
        {
            var category = await CreateCategory();

            var first = await CreateDecision(category);
            var second = new ArchitectureDecision
            {
                Title = "Mimari Yapı Seçimi",
                CategoryId = category.Id,
                ProblemAndNeed = "Uygun mimari yapı seçilmelidir.",
                CreatedAt = DateTime.Now.AddDays(-2),
                UpdatedAt = DateTime.Now.AddDays(-2)
            };

            _helper.Context.ArchitectureDecisions.Add(second);
            await _helper.Context.SaveChangesAsync();

            first.UpdatedAt = DateTime.Now;
            await _helper.Context.SaveChangesAsync();

            var result = await _controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var decisions = Assert.IsAssignableFrom<
                IEnumerable<ArchitectureDecision>>(viewResult.Model).ToList();

            Assert.Equal(first.Id, decisions[0].Id);
        }

        [Fact]
        public async Task Create_Get_KategorileriYuklemelidir()
        {
            await CreateCategory();

            var result = await _controller.Create();

            var viewResult = Assert.IsType<ViewResult>(result);

            Assert.IsType<ArchitectureDecision>(viewResult.Model);
            Assert.NotNull(_controller.ViewBag.Categories);
        }

        [Fact]
        public async Task Create_Post_GecerliKararKaydedilmelidir()
        {
            var category = await CreateCategory();

            var model = new ArchitectureDecision
            {
                Title = "Veritabanı Seçimi",
                CategoryId = category.Id,
                ProblemAndNeed = "Veritabanı teknolojisi belirlenmelidir.",
                SelectedDecision = new DecisionOption
                {
                    Name = "SQL Server",
                    CurrentDescription = "İlişkisel veritabanı"
                },
                Options = new List<DecisionOption>
                {
                    new DecisionOption
                    {
                        Name = "PostgreSQL",
                        CurrentDescription = "Alternatif veritabanı"
                    }
                }
            };

            var result = await _controller.Create(model);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(1,
                await _helper.Context.ArchitectureDecisions.CountAsync());

            Assert.Equal(2,
                await _helper.Context.DecisionOptions.CountAsync());

            var savedDecision = await _helper.Context.ArchitectureDecisions
                .Include(d => d.SelectedDecision)
                .FirstAsync();

            Assert.Equal("SQL Server", savedDecision.SelectedDecision!.Name);
            Assert.Equal("Veritabanı Seçimi", savedDecision.Title);
        }

        [Fact]
        public async Task Create_Post_SecilenKararBosIseViewDonmelidir()
        {
            var category = await CreateCategory();

            var model = new ArchitectureDecision
            {
                Title = "Veritabanı Seçimi",
                CategoryId = category.Id,
                ProblemAndNeed = "Veritabanı seçilmelidir.",
                SelectedDecision = null
            };

            var result = await _controller.Create(model);

            Assert.IsType<ViewResult>(result);
            Assert.False(_controller.ModelState.IsValid);

            Assert.Equal(0,
                await _helper.Context.ArchitectureDecisions.CountAsync());
        }

        [Fact]
        public async Task Create_Post_BosAlternatifAdiModelStateGecersizOlmalidir()
        {
            var category = await CreateCategory();

            var model = new ArchitectureDecision
            {
                Title = "Veritabanı Seçimi",
                CategoryId = category.Id,
                ProblemAndNeed = "Veritabanı seçilmelidir.",
                SelectedDecision = new DecisionOption
                {
                    Name = "SQL Server"
                },
                Options = new List<DecisionOption>
                {
                    new DecisionOption { Name = "" }
                }
            };

            var result = await _controller.Create(model);

            Assert.IsType<ViewResult>(result);
            Assert.False(_controller.ModelState.IsValid);
            Assert.Equal(0,
                await _helper.Context.ArchitectureDecisions.CountAsync());
        }

        [Fact]
        public async Task Edit_Get_GecerliKarariGoruntulemelidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            var result = await _controller.Edit(decision.Id);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ArchitectureDecision>(
                viewResult.Model);

            Assert.Equal(decision.Id, model.Id);
            Assert.NotNull(model.SelectedDecision);
        }

        [Fact]
        public async Task Edit_Get_NullId_ListeyeYonlendirmelidir()
        {
            var result = await _controller.Edit(null);

            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task Edit_Get_BulunamayanKarar_ListeyeYonlendirmelidir()
        {
            var result = await _controller.Edit(999);

            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task Edit_Post_IdUyusmazligi_NotFoundDonmelidir()
        {
            var model = new ArchitectureDecision
            {
                Id = 2
            };

            var result = await _controller.Edit(1, model);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_Post_GecerliKararGuncellenmelidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            var model = new ArchitectureDecision
            {
                Id = decision.Id,
                Title = "Güncellenmiş Karar Başlığı",
                CategoryId = category.Id,
                ProblemAndNeed = "Güncellenmiş problem açıklaması",
                SelectedDecision = new DecisionOption
                {
                    Id = decision.SelectedDecisionId!.Value,
                    Name = "SQL Server Güncel"
                },
                Options = new List<DecisionOption>()
            };

            var result = await _controller.Edit(decision.Id, model);

            Assert.IsType<RedirectToActionResult>(result);

            var updated = await _helper.Context.ArchitectureDecisions
                .Include(d => d.SelectedDecision)
                .FirstAsync(d => d.Id == decision.Id);

            Assert.Equal("Güncellenmiş Karar Başlığı", updated.Title);
            Assert.Equal("SQL Server Güncel", updated.SelectedDecision!.Name);
        }

        [Fact]
        public async Task Details_Get_GecerliKarariGoruntulemelidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            var result = await _controller.Details(decision.Id);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ArchitectureDecision>(
                viewResult.Model);

            Assert.Equal(decision.Id, model.Id);
            Assert.NotNull(model.Category);
            Assert.NotNull(model.SelectedDecision);
        }

        [Fact]
        public async Task Details_Get_NullId_ListeyeYonlendirmelidir()
        {
            var result = await _controller.Details(null);

            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task Details_Get_BulunamayanKarar_ListeyeYonlendirmelidir()
        {
            var result = await _controller.Details(999);

            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task Delete_Post_BulunanKarariSilmelidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            var result = await _controller.Delete(decision.Id);

            Assert.IsType<RedirectToActionResult>(result);

            Assert.False(
                await _helper.Context.ArchitectureDecisions
                    .AnyAsync(d => d.Id == decision.Id));
        }

        [Fact]
        public async Task Delete_Post_BulunamayanKarar_ListeyeYonlendirmelidir()
        {
            var result = await _controller.Delete(999);

            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task ExportPdf_Get_GecerliKarar_PdfDosyasiDonmelidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            var result = await _controller.ExportPdf(decision.Id);

            var fileResult = Assert.IsType<FileContentResult>(result);

            Assert.Equal("application/pdf", fileResult.ContentType);
            Assert.StartsWith("MimariKarar_", fileResult.FileDownloadName);
            Assert.Equal("%PDF",
                System.Text.Encoding.ASCII.GetString(
                    fileResult.FileContents, 0, 4));
        }

        [Fact]
        public async Task ExportPdf_Get_NullId_ListeyeYonlendirmelidir()
        {
            var result = await _controller.ExportPdf(null);

            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task ExportPdf_Get_BulunamayanKarar_ListeyeYonlendirmelidir()
        {
            var result = await _controller.ExportPdf(999);

            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
        }

        public void Dispose()
        {
            _helper.Dispose();
        }
    }
}
