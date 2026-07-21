using AtsProject.Configuration;
using AtsProject.Controllers.Module.JobPosting.Request;
using AtsProject.Controllers.Module.JobPosting.Response;
using AutoMapper;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BaseApplication.ProfileData;
using BaseApplication.JobPosting;
namespace AtsProject.Controllers.Module.JobPosting
{
    [Route("api/JobPosting")]
    [ApiController]
    public class JobPostingController : BaseController
    {
        //private readonly IJobPostingService _postringService;
        private readonly ILoggerService _logger;
        private readonly IMapper _mapper;
        private readonly GetLogedUserProfile _getLogedUser;
        private readonly JobPostingBase _jobPostingBase;
        public JobPostingController(JobPostingBase jobPosting, ILoggerService logger, IMapper mapper, GetLogedUserProfile logedUserProfile)
        {
            _jobPostingBase = jobPosting;
            _logger= logger;
            _mapper=mapper;
            _getLogedUser= logedUserProfile;
        }
        [HttpGet]
        [Route("GetAll")]
        public async Task<ActionResult<IEnumerable<JobPostingResponse>>> GetAllJobs()
        {
            try
            {
                await _logger.Add("Get Job Posting Api Fetching data from db");
                var data =await _jobPostingBase.GetJobPostingsBase();
                if (data == null|| !data.Any())
                {
                    await _logger.Add("Get Job Posting Api not found data");
                    return NotFound(data);
                }
                await _logger.Add("Get Job Posting Api Retrive Data Successfully");
                var mappedData= _mapper.Map<IEnumerable<JobPostingResponse>>(data);
                
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetById")]
        public async Task<ActionResult<JobPostingResponse>>GetById(int id)
        {
            try
            {
                await _logger.Add("Get Job Posting Api Fetching data from db");
                var data = await _jobPostingBase.GetJobPostingByIdBase(id);
                if (data == null)
                {
                    await _logger.Add("Get Job Posting Api not found data");
                    return NotFound(data);
                }
                await _logger.Add("Get Job Posting Api Retrive Data Successfully");
                var mappedData = _mapper.Map<JobPostingResponse>(data);
                mappedData.INTERVIEWERID = string.IsNullOrWhiteSpace(data.INTERVIEWERID)
                ? new List<string>()
                : data.INTERVIEWERID.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                    .Select(x => x.Trim())
                                    .ToList();
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        [Route("PostJob")]
        public async Task<ActionResult<ResponseMessage>> PostJob([FromBody]JobPostingPost jobPostingPost)
        {
            try
            {
                await _logger.Add("Posting new job.......");
                var mappeddata= _mapper.Map<JobPostingDto>(jobPostingPost);
                mappeddata.INTERVIEWERID = string.Join(",",jobPostingPost.INTERVIEWERID?.Where(x => !string.IsNullOrWhiteSpace(x)) ?? Enumerable.Empty<string>());
                var result = await _jobPostingBase.PostJobBase(mappeddata, _getLogedUser.GetUserId());
                if (result.IsSuccess)
                {
                    await _logger.Add("Job Posted successfully");
                    return Ok(result);
                }
                await _logger.Add("Oops something went wrong");
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("UpdateJob")]
        public async Task<ActionResult<ResponseMessage>>UpdateJobs([FromBody]JobPostingPut jobPostingPut)
        {
            try
            {
                await _logger.Add("Updating job.......");
                var mappeddata = _mapper.Map<JobPostingDto>(jobPostingPut);
                mappeddata.INTERVIEWERID = string.Join(",", jobPostingPut.INTERVIEWERID?.Where(x => !string.IsNullOrWhiteSpace(x)) ?? Enumerable.Empty<string>());
                var result = await _jobPostingBase.UpdateJobBase(mappeddata, _getLogedUser.GetUserId());
                if (result.IsSuccess)
                {
                    await _logger.Add("Job Updated successfully");
                    return Ok(result);
                }
                await _logger.Add("Oops something went wrong");
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        [Route("DeleteJob")]
        public async Task<ActionResult<ResponseMessage>>DeleteJob(int id)
        {
            try
            {
                await _logger.Add("Deleting job.......");
                var result = await _jobPostingBase.DeleteJobBase(id);
                if (result.IsSuccess)
                {
                    await _logger.Add("Job Deleted successfully");
                    return Ok(result);
                }
                await _logger.Add("Oops something went wrong");
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetActiveJob")]
        public async Task<ActionResult<IEnumerable<JobPostingResponse>>> GetActiveJobs()
        {
            try
            {
                await _logger.Add("Active Jobs Fetching data from db");
                var data = await _jobPostingBase.GetActiveJobs();
                if (data == null || !data.Any())
                {
                    await _logger.Add("No Active Job Found");
                    return NotFound(data);
                }
                await _logger.Add("Active Jobs Retrive Data Successfully");
                var jobList = data.ToList();
                var mappedData = _mapper.Map<List<JobPostingResponse>>(jobList);

                for (int i = 0; i < jobList.Count; i++)
                {
                    var ids = jobList[i].INTERVIEWERID;

                    mappedData[i].INTERVIEWERID = string.IsNullOrWhiteSpace(ids)
                        ? []
                        : ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                             .ToList();
                }

                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
