using AtsProject.Configuration;
using AtsProject.Controllers.Module.JobApplication.Request;
using AtsProject.Controllers.Module.JobApplication.Response;
using AtsProject.Controllers.Module.JobPosting.Response;
using AutoMapper;
using BaseApplication.JobApplication;
using BaseApplication.ProfileData;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace AtsProject.Controllers.Module.JobApplication
{
    [Route("JobApplication")]
    [ApiController]
    public class JobApplicationController : BaseController
    {
        private readonly JobApplicationBase _jobApplicationBase;
        private readonly ILoggerService _logger;
        private readonly IMapper _mapper;
        private readonly GetLogedUserProfile _getLogedUser;
        public JobApplicationController(JobApplicationBase jobApplicationBase, ILoggerService loggerService, IMapper mapper, GetLogedUserProfile getLogedUserProfile)
        {
            _jobApplicationBase=jobApplicationBase;
            _logger = loggerService;
            _mapper=mapper;
            _getLogedUser=getLogedUserProfile;
        }
        [HttpGet]
        [Route("GetAllJobApplication")]
        public async Task<IActionResult> GetllJobApplications()
        {
            try
            {
                await _logger.Add("Fetching all Job Application");
                var data = await _jobApplicationBase.GetJobApplicationBase();
                if(data==null && !data.Any())
                {
                    await _logger.Add("Get Job Application Api not found data");
                    return NotFound(data);
                }
                await _logger.Add("Get Job Application Api Retrive Data Successfully");
                var mappedData = _mapper.Map<IEnumerable<JobApplicationResponse>>(data);
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetApplicationById")]
        public async Task<IActionResult>GetJobApplicationById(int id)
        {
            try
            {
                await _logger.Add("Fetching Job Application");
                if (id == 0)
                {
                    await _logger.Add("Please select jobs");
                    return BadRequest("Please select jobs");
                }
                var data = await _jobApplicationBase.GetJobApplicationByIdBase(id);
                if (data == null)
                {
                    await _logger.Add("Data Not Found");
                    return NotFound("Data Not Found");
                }
                await _logger.Add("Get Job Application Api Retrive Data Successfully");
                var mappedData = _mapper.Map<JobApplicationResponse>(data);
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        [Route("AddJobApplicatioi")]
        public async Task<IActionResult>AddJobApplication(int jobid, List<string> candidateid)
        {
            try
            {
                if (jobid == 0)
                {
                    await _logger.Add("Please select job id");
                    return BadRequest("Please select Job Id");
                }
                if(candidateid == null)
                {
                    await _logger.Add("Please select candidate");
                    return BadRequest("Please select Candidates");
                }
                var response = await _jobApplicationBase.AddJobApplicationBase(jobid, candidateid, _getLogedUser.GetUserId());
                await _logger.Add("Api returning status code 200");
                return Ok(response);

            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("UpdateJobApplication")]
        public async Task<IActionResult>UpdateJobApplication(JobApplicationPutRequest jobApplicationPutRequest)
        {
            try
            {
                if(jobApplicationPutRequest == null)
                {
                    await _logger.Add("Job Application is null");
                    return BadRequest("Data Not Found");
                }
                var mappeddata = _mapper.Map<JobApplicationDto>(jobApplicationPutRequest);
                mappeddata.UpdatedBy = _getLogedUser.GetUserId();
                mappeddata.UpdatedDate= DateTime.UtcNow;
                var result = await _jobApplicationBase.UpdateJobApplicationBase(mappeddata);
                if (result.IsSuccess)
                {
                    await _logger.Add("Job Application updated Successfully.");
                    return Ok(result);
                }
                else
                {
                    await _logger.Add("Job Application data not updated");
                    return BadRequest(result);
                }
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        [Route("DeleteJobApplication")]
        public async Task<IActionResult> DeleteJobApplication(int id)
        {
            try
            {
                if (id == 0)
                {
                    await _logger.Add("Id Not Found");
                    return BadRequest("Id Not Found");
                }
                var result = await _jobApplicationBase.DeleteJobApplicationAsync(id);
                if (result.IsSuccess)
                {
                    await _logger.Add("Job Application deleted Successfully.");
                    return Ok(result);
                }
                else
                {
                    await _logger.Add("Job Application data not deleted");
                    return BadRequest(result);
                }
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetJobApplicationSummaryByJobid")]
        public async Task<IActionResult> GetJobApplicationSummaryByJobId(int jobid)
        {
            try
            {
                if (jobid == 0)
                {
                    await _logger.Add("Please select Job");
                    return BadRequest("Job Id not found");
                }
                var summarydata = await _jobApplicationBase.GetJobApplicationSummary(jobid);
                return Ok(summarydata);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetApplicationBYJobidandStatus")]
        public async Task<IActionResult> GetJobApplicationByStatus(int jobid, string status)
        {
            try
            {
                await _logger.Add("Fetching all Job Application based on jobid and status");
                if(jobid==0 || status == null)
                {
                    await _logger.Add("Jobid or Status Not Found");
                    return BadRequest("Job id or Status not found");
                }
                var jobappliationdata = await _jobApplicationBase.GetJobApplicationByStatusBase(jobid, status);
                if (jobappliationdata == null && !jobappliationdata.Any())
                {
                    await _logger.Add("Get Job Application By Jobid and Status Api not found data");
                    return NotFound(jobappliationdata);
                }
                await _logger.Add("Get Job Application By Jobid and Status Api Retrive Data Successfully");
                var mappedData = _mapper.Map<IEnumerable<JobDetailsForPipelineResponse>>(jobappliationdata);
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetApplicationByJobId")]
        public async Task<IActionResult> GetJobApplicationByJobId(int? jobid)
        {
            try
            {
                await _logger.Add("Fetching all Job Application based on jobid and status");
                if (jobid == 0)
                {
                    await _logger.Add("Jobid or Status Not Found");
                    return BadRequest("Job id or Status not found");
                }
                var jobappliationdata = await _jobApplicationBase.GetJobApplicationByJobIdBase(jobid);
                if (jobappliationdata == null && !jobappliationdata.Any())
                {
                    await _logger.Add("Get Job Application By Jobid Api not found data");
                    return NotFound(jobappliationdata);
                }
                await _logger.Add("Get Job Application By Jobid Api Retrive Data Successfully");
                var mappedData = _mapper.Map<IEnumerable<JobApplicationResponse>>(jobappliationdata);
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetApplicationByCandidateId")]
        public async Task<IActionResult> GetJobApplicationByCandidateId()
        {
            try
            {
                string candidateId = _getLogedUser.GetUserId();
                var applications = (await _jobApplicationBase
                    .GetJobApplicationBaseBYCandidate(candidateId.Trim())).ToList();

                if (applications.Count == 0)
                {
                    await _logger.Add("No job applications found for candidate");
                    return NotFound(applications);
                }

                await _logger.Add("Job applications retrieved successfully for candidate");
                return Ok(applications);
            }
            catch (Exception ex)
            {
                await _logger.Add("Api returning status code 500 internal server error", ex.Message);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred while retrieving candidate job applications.");
            }
        }
        [HttpPut]
        [Route("ChangeApplicationStatus")]
        public async Task<IActionResult> ChangeApplicationStatus(int? id, string status)
        {
            try
            {
                if (!id.HasValue || id.Value <= 0)
                {
                    await _logger.Add("A valid job application id is required");
                    return BadRequest("A valid job application id is required.");
                }

                if (string.IsNullOrWhiteSpace(status))
                {
                    await _logger.Add("Job application status is required");
                    return BadRequest("Job application status is required.");
                }
                var Authority=_getLogedUser.GetUserId();
                var result = await _jobApplicationBase.ChangeApplicationStatusBase(id, status, Authority);
                if (!result.IsSuccess)
                {
                    await _logger.Add(result.Message);
                    return BadRequest(result);
                }

                await _logger.Add("Job application status updated successfully");
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _logger.Add("Api returning status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while updating the job application status.");
            }
        }
    }
}
