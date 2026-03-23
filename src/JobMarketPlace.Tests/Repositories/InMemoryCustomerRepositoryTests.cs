using JobMarketPlace.Domain.Entities;
using JobMarketPlace.Infrastructure.Persistence.InMemory;

namespace JobMarketPlace.Tests.Repositories;

public class InMemoryCustomerRepositoryTests
{
    private readonly InMemoryCustomerRepository _repo = new();

    [Fact]
    public async Task AddAsync_And_GetByIdAsync_ReturnsCustomer()
    {
        var customer = new Customer { Id = Guid.NewGuid(), FirstName = "John", LastName = "Smith" };

        await _repo.AddAsync(customer);
        var result = await _repo.GetByIdAsync(customer.Id);

        Assert.NotNull(result);
        Assert.Equal("John", result.FirstName);
        Assert.Equal("Smith", result.LastName);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistent_ReturnsNull()
    {
        var result = await _repo.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task SearchAsync_ByLastNamePrefix_ReturnsMatches()
    {
        await _repo.AddAsync(new Customer { Id = Guid.NewGuid(), FirstName = "John", LastName = "Smith" });
        await _repo.AddAsync(new Customer { Id = Guid.NewGuid(), FirstName = "Jane", LastName = "Smithson" });
        await _repo.AddAsync(new Customer { Id = Guid.NewGuid(), FirstName = "Bob", LastName = "Jones" });

        var results = await _repo.SearchAsync("Smi", 1, 10);

        Assert.Equal(2, results.Count);
        Assert.All(results, c => Assert.StartsWith("Smi", c.LastName));
    }

    [Fact]
    public async Task SearchAsync_CaseInsensitive()
    {
        await _repo.AddAsync(new Customer { Id = Guid.NewGuid(), FirstName = "John", LastName = "Smith" });

        var results = await _repo.SearchAsync("smi", 1, 10);

        Assert.Single(results);
    }

    [Fact]
    public async Task SearchAsync_Pagination_WorksCorrectly()
    {
        for (int i = 0; i < 25; i++)
            await _repo.AddAsync(new Customer { Id = Guid.NewGuid(), FirstName = $"Test{i}", LastName = "Smith" });

        var page1 = await _repo.SearchAsync("Smith", 1, 10);
        var page2 = await _repo.SearchAsync("Smith", 2, 10);
        var page3 = await _repo.SearchAsync("Smith", 3, 10);

        Assert.Equal(10, page1.Count);
        Assert.Equal(10, page2.Count);
        Assert.Equal(5, page3.Count);
    }

    [Fact]
    public async Task SearchAsync_NoMatches_ReturnsEmpty()
    {
        await _repo.AddAsync(new Customer { Id = Guid.NewGuid(), FirstName = "John", LastName = "Smith" });

        var results = await _repo.SearchAsync("xyz", 1, 10);

        Assert.Empty(results);
    }

    [Fact]
    public async Task ExistsAsync_ExistingCustomer_ReturnsTrue()
    {
        var customer = new Customer { Id = Guid.NewGuid(), FirstName = "John", LastName = "Smith" };
        await _repo.AddAsync(customer);

        var exists = await _repo.ExistsAsync(customer.Id);

        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsAsync_NonExistent_ReturnsFalse()
    {
        var exists = await _repo.ExistsAsync(Guid.NewGuid());

        Assert.False(exists);
    }
}
