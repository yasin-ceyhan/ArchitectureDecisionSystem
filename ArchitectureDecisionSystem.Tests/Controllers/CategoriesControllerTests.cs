
using ArchitectureDecisionSystem.Controllers;
using ArchitectureDecisionSystem.Models;
using ArchitectureDecisionSystem.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ArchitectureDecisionSystem.Tests.Controllers
{
    public class CategoriesControllerTests : IDisposable
    {
        private readonly ControllerTestHelper _helper;
        private readonly CategoriesController _controller;

        public CategoriesControllerTests()
        {
            _helper = new ControllerTestHelper();

            _controller = new CategoriesController(_helper.Context);
            ControllerTestHelper.ConfigureController(_controller);
        }

        public void Dispose()
        {
            _helper.Dispose();
        }

        private async Task<Category> CreateCategory(string name = "Veritabanı")
        {
            var category = new Category
            {
                Name = name
            };

            _helper.Context.Categories.Add(category);
            await _helper.Context.SaveChangesAsync();

            return category;
        }

        [Fact]
        public async Task Index_KategorilerListelenmelidir()
        {
            await CreateCategory("Veritabanı");
            await CreateCategory("Mimari");

            var result = await _controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var categories = Assert.IsAssignableFrom<List<Category>>(viewResult.Model);

            Assert.Equal(2, categories.Count);
        }

        [Fact]
        public async Task Index_KategorilerGuncellenmeTarihineGoreSiralanmalidir()
        {
            var oldCategory = await CreateCategory("Eski kategori");
            var newCategory = await CreateCategory("Yeni kategori");

            oldCategory.UpdatedAt = DateTime.Now.AddDays(-2);
            newCategory.UpdatedAt = DateTime.Now;

            await _helper.Context.SaveChangesAsync();

            var result = await _controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var categories = Assert.IsAssignableFrom<List<Category>>(viewResult.Model);

            Assert.Equal("Yeni kategori", categories[0].Name);
            Assert.Equal("Eski kategori", categories[1].Name);
        }

        [Fact]
        public void Create_Get_KategoriFormunuGoruntulemelidir()
        {
            var result = _controller.Create();

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public async Task Create_Post_GecerliKategoriKaydedilmelidir()
        {
            var model = new Category
            {
                Name = "Veritabanı"
            };

            var result = await _controller.Create(model);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index",
                Assert.IsType<RedirectToActionResult>(result).ActionName);

            var category = await _helper.Context.Categories
                .FirstOrDefaultAsync(c => c.Name == "Veritabanı");

            Assert.NotNull(category);
            Assert.NotEqual(default, category.CreatedAt);
            Assert.Equal(category.CreatedAt, category.UpdatedAt);
        }

        [Fact]
        public async Task Create_Post_BosKategoriAdi_KayitReddedilmelidir()
        {
            var model = new Category
            {
                Name = ""
            };

            _controller.ModelState.AddModelError("Name", "Kategori adı zorunludur.");

            var result = await _controller.Create(model);

            Assert.IsType<ViewResult>(result);
            Assert.False(_controller.ModelState.IsValid);

            Assert.Equal(0,
                await _helper.Context.Categories.CountAsync());
        }

        [Fact]
        public async Task Create_Post_101KarakterliKategoriAdi_KayitReddedilmelidir()
        {
            var model = new Category
            {
                Name = new string('A', 101)
            };

            _controller.ModelState.AddModelError("Name", "Kategori adı en fazla 100 karakter olabilir.");

            var result = await _controller.Create(model);

            Assert.IsType<ViewResult>(result);
            Assert.False(_controller.ModelState.IsValid);

            Assert.Equal(0,
                await _helper.Context.Categories.CountAsync());
        }

        [Fact]
        public async Task Edit_Get_GecerliKategoriGoruntulenmelidir()
        {
            var category = await CreateCategory();

            var result = await _controller.Edit(category.Id);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Category>(viewResult.Model);

            Assert.Equal(category.Id, model.Id);
            Assert.Equal(category.Name, model.Name);
        }

        [Fact]
        public async Task Edit_Get_NullId_NotFoundDonmelidir()
        {
            var result = await _controller.Edit(null);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_Get_BulunamayanKategori_NotFoundDonmelidir()
        {
            var result = await _controller.Edit(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_Post_GecerliKategoriGuncellenmelidir()
        {
            var category = await CreateCategory();

            var oldUpdatedAt = category.UpdatedAt;

            var model = new Category
            {
                Id = category.Id,
                Name = "Güncellenmiş kategori"
            };

            var result = await _controller.Edit(category.Id, model);

            Assert.IsType<RedirectToActionResult>(result);

            var updatedCategory = await _helper.Context.Categories
                .FirstAsync(c => c.Id == category.Id);

            Assert.Equal("Güncellenmiş kategori", updatedCategory.Name);
            Assert.True(updatedCategory.UpdatedAt >= oldUpdatedAt);
        }

        [Fact]
        public async Task Edit_Post_IdUyusmazligi_NotFoundDonmelidir()
        {
            var category = await CreateCategory();

            var model = new Category
            {
                Id = category.Id + 1,
                Name = "Yeni ad"
            };

            var result = await _controller.Edit(category.Id, model);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_Post_GecersizKategoriBilgisiyleGuncellemeYapilmamalidir()
        {
            var category = await CreateCategory();

            var model = new Category
            {
                Id = category.Id,
                Name = ""
            };

            _controller.ModelState.AddModelError("Name", "Kategori adı zorunludur.");

            var result = await _controller.Edit(category.Id, model);

            Assert.IsType<ViewResult>(result);
            Assert.False(_controller.ModelState.IsValid);

            var unchangedCategory = await _helper.Context.Categories
                .FirstAsync(c => c.Id == category.Id);

            Assert.Equal("Veritabanı", unchangedCategory.Name);
        }

        [Fact]
        public async Task Delete_Get_GecerliKategoriGoruntulenmelidir()
        {
            var category = await CreateCategory();

            var result = await _controller.Delete(category.Id);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Category>(viewResult.Model);

            Assert.Equal(category.Id, model.Id);
        }

        [Fact]
        public async Task Delete_Get_NullId_NotFoundDonmelidir()
        {
            var result = await _controller.Delete(null);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_Get_BulunamayanKategori_NotFoundDonmelidir()
        {
            var result = await _controller.Delete(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteConfirmed_KararaBagliOlmayanKategoriSilinmelidir()
        {
            var category = await CreateCategory();

            var result = await _controller.DeleteConfirmed(category.Id);

            Assert.IsType<RedirectToActionResult>(result);

            Assert.False(
                await _helper.Context.Categories
                    .AnyAsync(c => c.Id == category.Id));
        }

        [Fact]
        public async Task DeleteConfirmed_KararaBagliKategoriSilinmemelidir()
        {
            var category = await CreateCategory();

            var decision = new ArchitectureDecision
            {
                Title = "Veritabanı teknolojisi seçimi",
                CategoryId = category.Id,
                Category = category,
                ProblemAndNeed = "Uygun veritabanı belirlenmelidir."
            };

            _helper.Context.ArchitectureDecisions.Add(decision);
            await _helper.Context.SaveChangesAsync();

            var result = await _controller.DeleteConfirmed(category.Id);

            Assert.IsType<RedirectToActionResult>(result);

            Assert.True(
                await _helper.Context.Categories
                    .AnyAsync(c => c.Id == category.Id));

            Assert.NotNull(_controller.TempData["Error"]);
        }

        [Fact]
        public async Task DeleteConfirmed_BulunamayanKategori_ListeyeYonlendirmelidir()
        {
            var result = await _controller.DeleteConfirmed(999);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirectResult.ActionName);
            Assert.NotNull(_controller.TempData["Error"]);
        }
    }
}
