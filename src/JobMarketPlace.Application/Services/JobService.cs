using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Exceptions;
using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.Services
{
    public class JobService : IJobService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IJobRepository _jobRepository;

        public JobService(ICustomerRepository customerRepository,
                          IJobRepository jobRepository)
        {
            _customerRepository = customerRepository;
            _jobRepository = jobRepository;
        }

        public async Task<JobResponse> CreateAsync(CreateJobRequestDto request)
        {
            var customerExist = await _customerRepository.ExistsAsync(request.CustomerId);
            if (!customerExist)
            {
                throw new NotFoundException("Customer", request.CustomerId);
            }

            var job = new Job()
            {
                Id = Guid.NewGuid(),
                StartDate = request.StartDate,
                DueDate = request.DueDate,
                Budget = request.Budget,
                Description = request.Description,
                CustomerId = request.CustomerId
            };

            await _jobRepository.AddAsync(job);
            return JobResponse.FromEntity(job);
        }

        public async Task<JobResponse> GetByIdAsync(Guid id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job is null) throw new NotFoundException("Job", id);
            return JobResponse.FromEntity(job);
        }

        public async Task<IReadOnlyList<JobResponse>> GetAllAsync(int page, int pageSize)
        {
            var jobs = await _jobRepository.GetAllAsync(page, pageSize);
            return jobs.Select(JobResponse.FromEntity).ToList();
        }

        public async Task<JobResponse> UpdateAsync(Guid id, UpdateJobRequestDto request)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job is null) throw new NotFoundException("Job", id);

            job.StartDate = request.StartDate;
            job.DueDate = request.DueDate;
            job.Budget = request.Budget;
            job.Description = request.Description;

            await _jobRepository.UpdateAsync(job);
            return JobResponse.FromEntity(job);
        }

        public async Task DeleteAsync(Guid id)
        {
            if (!await _jobRepository.DeleteAsync(id))
                throw new NotFoundException("Job", id);
        }
    }
}
