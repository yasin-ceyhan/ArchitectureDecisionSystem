
using ArchitectureDecisionSystem.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ArchitectureDecisionSystem.Tests.Helpers
{
    public class ControllerTestHelper : IDisposable
    {
        private readonly SqliteConnection _connection;

        public ApplicationDbContext Context { get; }

        public ControllerTestHelper()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new ApplicationDbContext(options);
            Context.Database.EnsureCreated();
        }

        public static void ConfigureController(Controller controller)
        {
            var httpContext = new DefaultHttpContext();

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            controller.TempData = new TempDataDictionary(
                httpContext,
                new TestTempDataProvider());
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }

    public class TestTempDataProvider : ITempDataProvider
    {
        private readonly Dictionary<string, object> _data = new();

        public IDictionary<string, object> LoadTempData(HttpContext context)
        {
            return new Dictionary<string, object>(_data);
        }

        public void SaveTempData(
            HttpContext context,
            IDictionary<string, object> values)
        {
            _data.Clear();

            foreach (var item in values)
            {
                _data[item.Key] = item.Value;
            }
        }
    }
}
