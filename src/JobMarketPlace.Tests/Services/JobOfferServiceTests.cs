using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Exceptions;
using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Application.Services;
using JobMarketPlace.Domain.Entities;
using JobMarketPlace.Domain.Enums;
using Moq;

namespace JobMarketPlace.Tests.Services;

public class JobOfferServiceTests
{
    private readonly Mock<IJobOfferRepository> _offerRepo = new();
    private readonly Mock<IJobRepository> _jobRepo = new();
    private readonly Mock<IContractorRepository> _contractorRepo = new();
    private readonly JobOfferService _service;

    public JobOfferServiceTests()
    {
        _service = new JobOfferService(_offerRepo.Object, _jobRepo.Object, _contractorRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsOffer()
    {
        var jobId = Guid.NewGuid();
        var contractorId = Guid.NewGuid();

        _jobRepo.Setup(r => r.ExistsAsync(jobId)).ReturnsAsync(true);
        _contractorRepo.Setup(r => r.ExistsAsync(contractorId)).ReturnsAsync(true);
        _jobRepo.Setup(r => r.GetByIdAsync(jobId)).ReturnsAsync(new Job
        {
            Id = jobId, CustomerId = Guid.NewGuid(), Description = "Test",
            Budget = 1000, StartDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(7)
        });

        var request = new CreateJobOfferRequestDto()
        {
            JobId = jobId,
            ContractorId = contractorId,
            Price = 800
        };

        var result = await _service.CreateAsync(request);

        Assert.Equal(jobId, result.JobId);
        Assert.Equal(contractorId, result.ContractorId);
        Assert.Equal(800, result.Price);
        Assert.Equal(JobOfferStatusEnum.Pending, result.Status);
    }

    [Fact]
    public async Task CreateAsync_NonExistentJob_ThrowsNotFound()
    {
        _jobRepo.Setup(r => r.ExistsAsync(It.IsAny<Guid>())).ReturnsAsync(false);

        var request = new CreateJobOfferRequestDto()
        {
            JobId = Guid.NewGuid(),
            ContractorId = Guid.NewGuid(),
            Price = 800
        };

        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_NonExistentContractor_ThrowsNotFound()
    {
        var jobId = Guid.NewGuid();
        _jobRepo.Setup(r => r.ExistsAsync(jobId)).ReturnsAsync(true);
        _contractorRepo.Setup(r => r.ExistsAsync(It.IsAny<Guid>())).ReturnsAsync(false);

        var request = new CreateJobOfferRequestDto()
        {
            JobId = jobId,
            ContractorId = Guid.NewGuid(),
            Price = 800
        };

        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_JobAlreadyAccepted_ThrowsConflict()
    {
        var jobId = Guid.NewGuid();
        var contractorId = Guid.NewGuid();

        _jobRepo.Setup(r => r.ExistsAsync(jobId)).ReturnsAsync(true);
        _contractorRepo.Setup(r => r.ExistsAsync(contractorId)).ReturnsAsync(true);
        _jobRepo.Setup(r => r.GetByIdAsync(jobId)).ReturnsAsync(new Job
        {
            Id = jobId, CustomerId = Guid.NewGuid(), Description = "Test",
            Budget = 1000, StartDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(7),
            AcceptedOfferId = Guid.NewGuid() // Already accepted
        });

        var request = new CreateJobOfferRequestDto()
        {
            JobId = jobId,
            ContractorId = contractorId,
            Price = 800
        };

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task AcceptAsync_ValidOffer_AcceptsAndRejectsOthers()
    {
        var jobId = Guid.NewGuid();
        var offerId = Guid.NewGuid();
        var otherOfferId = Guid.NewGuid();

        var offer = new JobOffer
        {
            Id = offerId, JobId = jobId, ContractorId = Guid.NewGuid(),
            Price = 800, Status = JobOfferStatusEnum.Pending, CreatedDate = DateTime.UtcNow
        };
        var otherOffer = new JobOffer
        {
            Id = otherOfferId, JobId = jobId, ContractorId = Guid.NewGuid(),
            Price = 900, Status = JobOfferStatusEnum.Pending, CreatedDate = DateTime.UtcNow
        };
        var job = new Job
        {
            Id = jobId, CustomerId = Guid.NewGuid(), Description = "Test",
            Budget = 1000, StartDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(7)
        };

        _offerRepo.Setup(r => r.GetByIdAsync(offerId)).ReturnsAsync(offer);
        _jobRepo.Setup(r => r.GetByIdAsync(jobId)).ReturnsAsync(job);
        _offerRepo.Setup(r => r.GetByJobIdAsync(jobId)).ReturnsAsync(new List<JobOffer> { offer, otherOffer });

        var result = await _service.AcceptAsync(offerId);

        Assert.Equal(JobOfferStatusEnum.Accepted, result.Status);
        Assert.Equal(JobOfferStatusEnum.Rejected, otherOffer.Status);
        _jobRepo.Verify(r => r.UpdateAsync(It.Is<Job>(j => j.AcceptedOfferId == offerId)), Times.Once);
        _offerRepo.Verify(r => r.UpdateRangeAsync(It.Is<IEnumerable<JobOffer>>(
            offers => offers.All(o => o.Status == JobOfferStatusEnum.Rejected))), Times.Once);
    }

    [Fact]
    public async Task AcceptAsync_AlreadyAcceptedOffer_ThrowsConflict()
    {
        var offer = new JobOffer
        {
            Id = Guid.NewGuid(), JobId = Guid.NewGuid(), ContractorId = Guid.NewGuid(),
            Price = 800, Status = JobOfferStatusEnum.Accepted, CreatedDate = DateTime.UtcNow
        };

        _offerRepo.Setup(r => r.GetByIdAsync(offer.Id)).ReturnsAsync(offer);

        await Assert.ThrowsAsync<ConflictException>(() => _service.AcceptAsync(offer.Id));
    }

    [Fact]
    public async Task AcceptAsync_NonExistentOffer_ThrowsNotFound()
    {
        _offerRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((JobOffer?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.AcceptAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task DeleteAsync_NonExistent_ThrowsNotFound()
    {
        _offerRepo.Setup(r => r.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(Guid.NewGuid()));
    }
}
