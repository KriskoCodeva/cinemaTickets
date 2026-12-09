using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CinemaTickets.Tests;

public class ProducerServiceTests
{
    [Fact]
    public async Task Delete_removes_producer_but_preserves_actor_with_same_id()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Actors.Add(new Actor { Id = 42, FullName = "Test Actor", Bio = "Actor biography", ProfilePictureURL = "/images/person.svg" });
        db.Producers.Add(new Producer { Id = 42, FullName = "Test Producer", Bio = "Producer biography", ProfilePictureURL = "/images/person.svg" });
        await db.SaveChangesAsync();

        await new ProducersService(db).Delete(42);

        db.ChangeTracker.Clear();
        Assert.True(await db.Actors.AnyAsync(a => a.Id == 42));
        Assert.False(await db.Producers.AnyAsync(p => p.Id == 42));
    }
}
