using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Exceptions;
using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Application.Services;
using JobMarketPlace.Domain.Entities;
using Moq;

namespace JobMarketPlace.Tests.Services;

public class JobServiceTests
{
    private readonly Mock<IJobRepository> _jobRepo = new();
    private readonly Mock<ICustomerRepository> _customerRepo = new();
    private readonly JobService _service;

    public JobServiceTests()
    {
        _service = new JobService(_customerRepo.Object, _jobRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsJob()
    {
        var customerId = Guid.NewGuid();
        _customerRepo.Setup(r => r.ExistsAsync(customerId)).ReturnsAsync(true);

        var request = new CreateJobRequestDto()
        {
            StartDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7),
            Budget = 1000,
            Description = "Build a website",
            CustomerId = customerId
        };

        var result = await _service.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Build a website", result.Description);
        Assert.Equal(1000, result.Budget);
        _jobRepo.Verify(r => r.AddAsync(It.IsAny<Job>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NonExistentCustomer_ThrowsNotFound()
    {
        var customerId = Guid.NewGuid();
        _customerRepo.Setup(r => r.ExistsAsync(customerId)).ReturnsAsync(false);

        var request = new CreateJobRequestDto()
        {
            StartDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7),
            Budget = 1000,
            Description = "Build a website",
            CustomerId = customerId
        };

        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task GetByIdAsync_ExistingJob_ReturnsJob()
    {
        var jobId = Guid.NewGuid();
        _jobRepo.Setup(r => r.GetByIdAsync(jobId)).ReturnsAsync(new Job
        {
            Id = jobId,
            StartDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7),
            Budget = 500,
            Description = "Test",
            CustomerId = Guid.NewGuid()
        });

        var result = await _service.GetByIdAsync(jobId);

        Assert.Equal(jobId, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistent_ThrowsNotFound()
    {
        _jobRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Job?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task UpdateAsync_ExistingJob_UpdatesAndReturns()
    {
        var jobId = Guid.NewGuid();
        _jobRepo.Setup(r => r.GetByIdAsync(jobId)).ReturnsAsync(new Job
        {
            Id = jobId,
            StartDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7),
            Budget = 500,
            Description = "Old",
            CustomerId = Guid.NewGuid()
        });

        var request = new UpdateJobRequestDto()
        {
            StartDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7),
            Budget = 2000,
            Description = "Updated description"
        };

        var result = await _service.UpdateAsync(jobId, request);

        Assert.Equal("Updated description", result.Description);
        Assert.Equal(2000, result.Budget);
        _jobRepo.Verify(r => r.UpdateAsync(It.IsAny<Job>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistent_ThrowsNotFound()
    {
        _jobRepo.Setup(r => r.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(Guid.NewGuid()));
    }
}
