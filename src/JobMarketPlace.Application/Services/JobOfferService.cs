using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Exceptions;
using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;
using JobMarketPlace.Domain.Enums;

namespace JobMarketPlace.Application.Services
{
    public class JobOfferService : IJobOfferService
    {
        private readonly IJobOfferRepository _offerRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IContractorRepository _contractorRepository;

        public JobOfferService(
            IJobOfferRepository offerRepository,
            IJobRepository jobRepository,
            IContractorRepository contractorRepository)
        {
            _offerRepository = offerRepository;
            _jobRepository = jobRepository;
            _contractorRepository = contractorRepository;
        }

        public async Task<JobOfferResponse> CreateAsync(CreateJobOfferRequestDto request)
        {
            if (!await _jobRepository.ExistsAsync(request.JobId))
                throw new NotFoundException("Job", request.JobId);

            if (!await _contractorRepository.ExistsAsync(request.ContractorId))
                throw new NotFoundException("Contractor", request.ContractorId);

            var job = await _jobRepository.GetByIdAsync(request.JobId);
            if (job!.AcceptedOfferId.HasValue)
                throw new ConflictException("This job already has an accepted offer.");

            var offer = new JobOffer
            {
                Id = Guid.NewGuid(),
                JobId = request.JobId,
                ContractorId = request.ContractorId,
                Price = request.Price,
                CreatedDate = DateTime.UtcNow,
                Status = JobOfferStatusEnum.Pending
            };

            await _offerRepository.AddAsync(offer);
            return JobOfferResponse.FromEntity(offer);
        }

        public async Task<JobOfferResponse> GetByIdAsync(Guid id)
        {
            var offer = await _offerRepository.GetByIdAsync(id);
            if (offer is null) throw new NotFoundException("JobOffer", id);
            return JobOfferResponse.FromEntity(offer);
        }

        public async Task<IReadOnlyList<JobOfferResponse>> GetByJobIdAsync(Guid jobId)
        {
            var offers = await _offerRepository.GetByJobIdAsync(jobId);
            return offers.Select(JobOfferResponse.FromEntity).ToList();
        }

        public async Task<JobOfferResponse> AcceptAsync(Guid offerId)
        {
            var offer = await _offerRepository.GetByIdAsync(offerId);
            if (offer is null) throw new NotFoundException("JobOffer", offerId);

            if (offer.Status != JobOfferStatusEnum.Pending)
                throw new ConflictException($"JobOffer is already {offer.Status}.");

            var job = await _jobRepository.GetByIdAsync(offer.JobId);
            if (job is null) throw new NotFoundException("Job", offer.JobId);

            if (job.AcceptedOfferId.HasValue)
                throw new ConflictException("This job already has an accepted offer.");

            // Accept this offer
            offer.Status = JobOfferStatusEnum.Accepted;
            await _offerRepository.UpdateAsync(offer);

            // Reject all other pending offers for this job
            var otherOffers = await _offerRepository.GetByJobIdAsync(offer.JobId);
            var pendingOthers = otherOffers
                .Where(o => o.Id != offerId && o.Status == JobOfferStatusEnum.Pending)
                .ToList();

            foreach (var other in pendingOthers)
                other.Status = JobOfferStatusEnum.Rejected;

            if (pendingOthers.Count > 0)
                await _offerRepository.UpdateRangeAsync(pendingOthers);

            // Update the job
            job.AcceptedOfferId = offerId;
            await _jobRepository.UpdateAsync(job);

            return JobOfferResponse.FromEntity(offer);
        }

        public async Task DeleteAsync(Guid id)
        {
            if (!await _offerRepository.DeleteAsync(id))
                throw new NotFoundException("JobOffer", id);
        }
    }
}
