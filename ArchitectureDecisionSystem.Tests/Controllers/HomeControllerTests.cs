
using ArchitectureDecisionSystem.Controllers;
using ArchitectureDecisionSystem.Models;
using ArchitectureDecisionSystem.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ArchitectureDecisionSystem.Tests.Controllers
{
    public class HomeControllerTests : IDisposable
    {
        private readonly ControllerTestHelper _helper;
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _helper = new ControllerTestHelper();

            _controller = new HomeController(_helper.Context);
            ControllerTestHelper.ConfigureController(_controller);
        }

        public void Dispose()
        {
            _helper.Dispose();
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

        private async Task<ArchitectureDecision> CreateDecision(
            Category category,
            string title = "Veritabanı seçimi",
            DateTime? updatedAt = null)
        {
            var decision = new ArchitectureDecision
            {
                Title = title,
                CategoryId = category.Id,
                Category = category,
                ProblemAndNeed = "Uygun veritabanı belirlenmelidir.",
                UpdatedAt = updatedAt ?? DateTime.Now
            };

            _helper.Context.ArchitectureDecisions.Add(decision);
            await _helper.Context.SaveChangesAsync();

            return decision;
        }

        private async Task<DecisionOption> CreateOption(
            ArchitectureDecision decision,
            string name)
        {
            var option = new DecisionOption
            {
                ArchitectureDecisionId = decision.Id,
                ArchitectureDecision = decision,
                Name = name,
                InitialDescription = "İlk açıklama",
                CurrentDescription = "Güncel açıklama"
            };

            _helper.Context.DecisionOptions.Add(option);
            await _helper.Context.SaveChangesAsync();

            return option;
        }

        [Fact]
        public async Task Index_AnaSayfaGoruntulenmelidir()
        {
            var result = await _controller.Index();

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public async Task Index_KararSayisiDogruHesaplanmalidir()
        {
            var category = await CreateCategory();

            await CreateDecision(category, "Karar 1");
            await CreateDecision(category, "Karar 2");

            await _controller.Index();

            Assert.Equal(2, (int)_controller.ViewBag.DecisionCount);
        }

        [Fact]
        public async Task Index_KategoriSayisiDogruHesaplanmalidir()
        {
            await CreateCategory();

            _helper.Context.Categories.Add(new Category
            {
                Name = "Mimari"
            });

            _helper.Context.Categories.Add(new Category
            {
                Name = "Güvenlik"
            });

            await _helper.Context.SaveChangesAsync();

            await _controller.Index();

            Assert.Equal(3, (int)_controller.ViewBag.CategoryCount);
        }

        [Fact]
        public async Task Index_AlternatifSayisiDogruHesaplanmalidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            await CreateOption(decision, "SQL Server");
            await CreateOption(decision, "PostgreSQL");

            await _controller.Index();

            Assert.Equal(2, (int)_controller.ViewBag.OptionCount);
        }

        [Fact]
        public async Task Index_KararGecmisiSayisiDogruHesaplanmalidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            var previousOption = await CreateOption(decision, "SQL Server");
            var newOption = await CreateOption(decision, "PostgreSQL");

            for (int i = 0; i < 2; i++)
            {
                _helper.Context.DecisionHistory.Add(new DecisionHistory
                {
                    ArchitectureDecisionId = decision.Id,
                    ArchitectureDecision = decision,
                    PreviousDecisionOptionId = previousOption.Id,
                    PreviousDecisionOption = previousOption,
                    NewDecisionOptionId = newOption.Id,
                    NewDecisionOption = newOption,
                    PreviousDescription = "Eski açıklama",
                    NewDescription = "Yeni açıklama"
                });
            }

            await _helper.Context.SaveChangesAsync();

            await _controller.Index();

            Assert.Equal(2, (int)_controller.ViewBag.HistoryCount);
        }

        [Fact]
        public async Task Index_SonGuncellenenEnFazlaBesKarariGetirmelidir()
        {
            var category = await CreateCategory();

            for (int i = 0; i < 7; i++)
            {
                await CreateDecision(
                    category,
                    $"Karar {i}",
                    DateTime.Now.AddDays(i));
            }

            await _controller.Index();

            var recentDecisions =
                Assert.IsAssignableFrom<List<ArchitectureDecision>>(
                    _controller.ViewBag.RecentDecisions);

            Assert.Equal(5, recentDecisions.Count);
            Assert.Equal("Karar 6", recentDecisions[0].Title);
            Assert.Equal("Karar 2", recentDecisions[4].Title);
        }

        [Fact]
        public async Task Index_SonKararDegisikliklerininEnFazlaBesiniGetirmelidir()
        {
            var category = await CreateCategory();
            var decision = await CreateDecision(category);

            for (int i = 0; i < 7; i++)
            {
                var previousOption = await CreateOption(
                    decision, $"Eski seçenek {i}");

                var newOption = await CreateOption(
                    decision, $"Yeni seçenek {i}");

                _helper.Context.DecisionHistory.Add(new DecisionHistory
                {
                    ArchitectureDecisionId = decision.Id,
                    ArchitectureDecision = decision,
                    PreviousDecisionOptionId = previousOption.Id,
                    PreviousDecisionOption = previousOption,
                    NewDecisionOptionId = newOption.Id,
                    NewDecisionOption = newOption,
                    ChangedAt = DateTime.Now.AddDays(i)
                });

                await _helper.Context.SaveChangesAsync();
            }

            await _controller.Index();

            var recentHistories =
                Assert.IsAssignableFrom<List<DecisionHistory>>(
                    _controller.ViewBag.RecentHistories);

            Assert.Equal(5, recentHistories.Count);
            Assert.True(
                recentHistories[0].ChangedAt >
                recentHistories[4].ChangedAt);
        }

        [Fact]
        public async Task Index_BosVeritabanindaHataVermedenAcIlmalidir()
        {
            var result = await _controller.Index();

            Assert.IsType<ViewResult>(result);

            Assert.Equal(0, (int)_controller.ViewBag.DecisionCount);
            Assert.Equal(0, (int)_controller.ViewBag.CategoryCount);
            Assert.Equal(0, (int)_controller.ViewBag.OptionCount);
            Assert.Equal(0, (int)_controller.ViewBag.HistoryCount);

            var decisions =
                Assert.IsAssignableFrom<List<ArchitectureDecision>>(
                    _controller.ViewBag.RecentDecisions);

            var histories =
                Assert.IsAssignableFrom<List<DecisionHistory>>(
                    _controller.ViewBag.RecentHistories);

            Assert.Empty(decisions);
            Assert.Empty(histories);
        }
    }
}
