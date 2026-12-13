
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ArchitectureDecisionSystem.Models;
using Xunit;

namespace ArchitectureDecisionSystem.Tests.Models
{
    public class ModelValidationTests
    {
        private static bool IsModelValid(object model)
        {
            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            return Validator.TryValidateObject(
                model,
                context,
                results,
                validateAllProperties: true
            );
        }

        // CATEGORY TESTLERİ

        [Fact]
        public void Category_BosAd_Gecersiz()
        {
            var category = new Category { Name = "" };

            Assert.False(IsModelValid(category));
        }

        [Fact]
        public void Category_101Karakter_Gecersiz()
        {
            var category = new Category
            {
                Name = new string('A', 101)
            };

            Assert.False(IsModelValid(category));
        }

        [Fact]
        public void Category_100Karakter_Gecerli()
        {
            var category = new Category
            {
                Name = new string('A', 100)
            };

            Assert.True(IsModelValid(category));
        }

        [Fact]
        public void Category_GecerliAd_Gecerli()
        {
            var category = new Category { Name = "Veritabanı" };

            Assert.True(IsModelValid(category));
        }

        [Fact]
        public void Category_TarihAlanlari_Atanmis()
        {
            var category = new Category { Name = "Test" };

            Assert.NotEqual(default(DateTime), category.CreatedAt);
            Assert.NotEqual(default(DateTime), category.UpdatedAt);
        }

        [Fact]
        public void Category_Koleksiyonu_BosBaslar()
        {
            var category = new Category();

            Assert.NotNull(category.ArchitectureDecisions);
            Assert.Empty(category.ArchitectureDecisions);
        }

        // ARCHITECTURE DECISION TESTLERİ

        [Fact]
        public void ArchitectureDecision_BosBaslik_Gecersiz()
        {
            var decision = new ArchitectureDecision
            {
                Title = "",
                CategoryId = 1,
                ProblemAndNeed = "Test açıklaması"
            };

            Assert.False(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_201KarakterBaslik_Gecersiz()
        {
            var decision = new ArchitectureDecision
            {
                Title = new string('A', 201),
                CategoryId = 1,
                ProblemAndNeed = "Test açıklaması"
            };

            Assert.False(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_200KarakterBaslik_Gecerli()
        {
            var decision = new ArchitectureDecision
            {
                Title = new string('A', 200),
                CategoryId = 1,
                ProblemAndNeed = "Test açıklaması"
            };

            Assert.True(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_KategoriIdSifir_Gecersiz()
        {
            var decision = new ArchitectureDecision
            {
                Title = "Test kararı",
                CategoryId = 0,
                ProblemAndNeed = "Test açıklaması"
            };

            Assert.False(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_NegatifKategoriId_Gecersiz()
        {
            var decision = new ArchitectureDecision
            {
                Title = "Test kararı",
                CategoryId = -1,
                ProblemAndNeed = "Test açıklaması"
            };

            Assert.False(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_PozitifKategoriId_Gecerli()
        {
            var decision = new ArchitectureDecision
            {
                Title = "Test kararı",
                CategoryId = 1,
                ProblemAndNeed = "Test açıklaması"
            };

            Assert.True(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_BosProblemAndNeed_Gecersiz()
        {
            var decision = new ArchitectureDecision
            {
                Title = "Test kararı",
                CategoryId = 1,
                ProblemAndNeed = ""
            };

            Assert.False(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_SelectedDecisionIdNull_Gecerli()
        {
            var decision = new ArchitectureDecision
            {
                Title = "Test kararı",
                CategoryId = 1,
                ProblemAndNeed = "Test açıklaması",
                SelectedDecisionId = null
            };

            Assert.True(IsModelValid(decision));
        }

        [Fact]
        public void ArchitectureDecision_Koleksiyonlari_BosBaslar()
        {
            var decision = new ArchitectureDecision();

            Assert.NotNull(decision.Options);
            Assert.NotNull(decision.DecisionHistories);

            Assert.Empty(decision.Options);
            Assert.Empty(decision.DecisionHistories);
        }

        [Fact]
        public void ArchitectureDecision_TarihAlanlari_Atanmis()
        {
            var decision = new ArchitectureDecision();

            Assert.NotEqual(default(DateTime), decision.CreatedAt);
            Assert.NotEqual(default(DateTime), decision.UpdatedAt);
        }

        // DECISION OPTION TESTLERİ

        [Fact]
        public void DecisionOption_BosName_Gecersiz()
        {
            var option = new DecisionOption { Name = "" };

            Assert.False(IsModelValid(option));
        }

        [Fact]
        public void DecisionOption_201KarakterName_Gecersiz()
        {
            var option = new DecisionOption
            {
                Name = new string('A', 201)
            };

            Assert.False(IsModelValid(option));
        }

        [Fact]
        public void DecisionOption_200KarakterName_Gecerli()
        {
            var option = new DecisionOption
            {
                Name = new string('A', 200)
            };

            Assert.True(IsModelValid(option));
        }

        [Fact]
        public void DecisionOption_NullDescriptions_Gecerli()
        {
            var option = new DecisionOption
            {
                Name = "Test seçeneği",
                InitialDescription = null,
                CurrentDescription = null
            };

            Assert.True(IsModelValid(option));
        }

        [Fact]
        public void DecisionOption_Aciklamalar_DegerleriniKorur()
        {
            var option = new DecisionOption
            {
                Name = "Test seçeneği",
                InitialDescription = "İlk açıklama",
                CurrentDescription = "Güncel açıklama"
            };

            Assert.Equal("İlk açıklama", option.InitialDescription);
            Assert.Equal("Güncel açıklama", option.CurrentDescription);
        }

        // DECISION HISTORY TESTLERİ

        [Fact]
        public void DecisionHistory_NullDescriptions_Gecerli()
        {
            var history = new DecisionHistory
            {
                PreviousDescription = null,
                NewDescription = null
            };

            Assert.True(IsModelValid(history));
        }

        [Fact]
        public void DecisionHistory_Aciklamalar_DegerleriniKorur()
        {
            var history = new DecisionHistory
            {
                PreviousDescription = "Önceki açıklama",
                NewDescription = "Yeni açıklama"
            };

            Assert.Equal("Önceki açıklama", history.PreviousDescription);
            Assert.Equal("Yeni açıklama", history.NewDescription);
        }

        [Fact]
        public void DecisionHistory_ChangedAt_Atanmis()
        {
            var history = new DecisionHistory();

            Assert.NotEqual(default(DateTime), history.ChangedAt);
        }

        [Fact]
        public void DecisionHistory_NavigationProperties_Atanmis()
        {
            var history = new DecisionHistory();

            Assert.NotNull(history.ArchitectureDecision);
            Assert.NotNull(history.PreviousDecisionOption);
            Assert.NotNull(history.NewDecisionOption);
        }
    }
}
