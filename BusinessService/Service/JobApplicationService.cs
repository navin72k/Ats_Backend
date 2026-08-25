using ApplicationGate.DbContext;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace BusinessService.Service
{
    public class JobApplicationService: IJobApplicationService
    {
        private readonly JobApplicationDbContext _jobApplicationDbContext;
        private readonly IMapper _mapper;
        

        public JobApplicationService(IMapper mapper, JobApplicationDbContext jobApplicationDbContext)
        {
            _mapper = mapper;
            _jobApplicationDbContext = jobApplicationDbContext;
        }

        public async Task<IEnumerable<JobApplicationDto>> GetJobApplicationAsync()
        {
            var  JodApplicationList= await _jobApplicationDbContext.jobApplications.ToListAsync();
            var mappdedJobApplicationList = _mapper.Map<IEnumerable<JobApplicationDto>>(JodApplicationList);
            return mappdedJobApplicationList;
        }
        public async Task<JobApplicationDto> GetJobApplicationByIdAsync(int? id)
        {
            var jobApplicationData = await _jobApplicationDbContext.jobApplications.FirstOrDefaultAsync(j =>j.JobApplicationId == id);
            return _mapper.Map<JobApplicationDto>(jobApplicationData);
        }
        public async Task<ResponseMessage> AddJobApplicationAsync(JobApplicationDto jobApplicationDto)
        {
            try
            {
                if (jobApplicationDto == null) return new ResponseMessage { IsSuccess = false, Message = "Job application data is null." };
                var mappedJobApplication = _mapper.Map<JobApplication>(jobApplicationDto);
                await _jobApplicationDbContext.jobApplications.AddAsync(mappedJobApplication);
                await _jobApplicationDbContext.SaveChangesAsync();
                return new ResponseMessage { IsSuccess = true, Message = "Job application added successfully." };
            }
            catch(Exception ex)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
            
        }
        public async Task<ResponseMessage> UpdateJobApplicationAsync(JobApplicationDto jobApplicationDto)
        {
            if (jobApplicationDto == null) return new ResponseMessage { IsSuccess = false, Message = "Job application data is null." };
            var existingJobApplication = await _jobApplicationDbContext.jobApplications.FirstOrDefaultAsync(j => j.JobApplicationId == jobApplicationDto.JobApplicationId);
            if (existingJobApplication == null) return new ResponseMessage { IsSuccess = false, Message = "Job application not found." };
            _mapper.Map(jobApplicationDto, existingJobApplication);
            _jobApplicationDbContext.jobApplications.Update(existingJobApplication);
            await _jobApplicationDbContext.SaveChangesAsync();
            return new ResponseMessage { IsSuccess = true, Message = "Job application updated successfully." };
        }
        public async Task<ResponseMessage> DeleteJobApplicationAsync(int id)
        {
            var existingJobApplication = await _jobApplicationDbContext.jobApplications.FirstOrDefaultAsync(j => j.JobApplicationId == id);
            if (existingJobApplication == null) return new ResponseMessage { IsSuccess = false, Message = "Job application not found." };
            _jobApplicationDbContext.jobApplications.Remove(existingJobApplication);
            await _jobApplicationDbContext.SaveChangesAsync();
            return new ResponseMessage { IsSuccess = true, Message = "Job application deleted successfully." };
        }
        public async Task<IEnumerable<JobApplicationDto>> GetJobApplicationByStatus(int jobid, string status)
        {
            var JodApplicationList = await _jobApplicationDbContext.jobApplications.Where(jb => jb.JobId == jobid && jb.Status == status).ToListAsync();
            var mappdedJobApplicationList = _mapper.Map<IEnumerable<JobApplicationDto>>(JodApplicationList);
            return mappdedJobApplicationList;
        }
        public async Task<IEnumerable<JobApplicationDto>> GetJobApplicationByJobId(int? jobId)
        {
            var JodApplicationList = await _jobApplicationDbContext.jobApplications.Where(jb => jb.JobId == jobId).ToListAsync();
            var mappdedJobApplicationList = _mapper.Map<IEnumerable<JobApplicationDto>>(JodApplicationList);
            return mappdedJobApplicationList;
        }
        public async Task<ResponseMessage> ChangeApplicationStatus(int? id, string status)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return new ResponseMessage { IsSuccess = false, Message = "A valid job application id is required." };
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                return new ResponseMessage { IsSuccess = false, Message = "Job application status is required." };
            }

            try
            {
                var jobApplication = new JobApplication
                {
                    JobApplicationId = id.Value,
                    Status = status.Trim()
                };

                _jobApplicationDbContext.jobApplications.Attach(jobApplication);
                _jobApplicationDbContext.Entry(jobApplication)
                    .Property(application => application.Status)
                    .IsModified = true;

                var affectedRows = await _jobApplicationDbContext.SaveChangesAsync();

                // Important: remove the partial entity from EF Core tracking.
                _jobApplicationDbContext.Entry(jobApplication).State = EntityState.Detached;

                if (affectedRows == 0)
                {
                    return new ResponseMessage { IsSuccess = false, Message = "Job application not found." };
                }

                return new ResponseMessage { IsSuccess = true, Message = "Job application status updated successfully." };
            }
            catch (DbUpdateException)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Unable to update the job application status due to a database error."
                };
            }
            catch (Exception)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "An unexpected error occurred while updating the job application status."
                };
            }
        }
        public async Task<IEnumerable<JobApplicationDto>> GetJobApplicationByCandidate(string candidateId)
        {
            if (string.IsNullOrWhiteSpace(candidateId))
            {
                return new List<JobApplicationDto>();
            }
            var jobApplicationList = await _jobApplicationDbContext.jobApplications
                .Where(jb => jb.CandidateId == candidateId)
                .ToListAsync();
            var mappedJobApplicationList = _mapper.Map<IEnumerable<JobApplicationDto>>(jobApplicationList);
            return mappedJobApplicationList;
        }
    }
}
