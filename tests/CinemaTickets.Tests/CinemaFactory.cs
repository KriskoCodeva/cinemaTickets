using System.Net;
using cinemaTickets.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CinemaTickets.Tests
{
    // Starts the real application, but with SQLite in memory instead of SQL Server.
    public sealed class CinemaFactory : WebApplicationFactory<Program>
    {
        // These exist only in the test database in memory.
        private const string AdminEmail = "admin@example.com";
        private const string AdminPassword = "Test-Password-1";

        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        public CinemaFactory()
        {
            _connection.Open();

            // Create the tables and the example data before the application starts.
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options;
            using (var db = new ApplicationDbContext(options))
            {
                db.Database.EnsureCreated();
                DbSeeder.SeedAsync(db).GetAwaiter().GetResult();
            }

            ClientOptions.BaseAddress = new Uri("https://localhost");
            ClientOptions.AllowAutoRedirect = false;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Admin:Email", AdminEmail);
            builder.UseSetting("Admin:Password", AdminPassword);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(_connection));
            });
        }

        // A browser in which the administrator has already logged in.
        public async Task<HttpClient> CreateAdminClientAsync()
        {
            var client = CreateClient();
            var response = await client.PostFormAsync("/Account/Login", new()
            {
                ["Email"] = AdminEmail,
                ["Password"] = AdminPassword
            });
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            return client;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                _connection.Dispose();
            }
        }
    }
}
