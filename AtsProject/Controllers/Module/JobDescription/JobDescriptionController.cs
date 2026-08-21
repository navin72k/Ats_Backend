using AtsProject.Configuration;
using AtsProject.Controllers.Module.JobDescription.Request;
using BaseApplication.JobDescription;
using BaseApplication.ProfileData;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.AspNetCore.Mvc;

namespace AtsProject.Controllers.Module.JobDescription
{
    [Route("api/v1/job-descriptions")]
    public sealed class JobDescriptionController : BaseController
    {
        private readonly JobDescriptionBase _jobDescriptionBase;
        private readonly GetLogedUserProfile _loggedUserProfile;
        private readonly ILoggerService _logger;

        public JobDescriptionController(
            JobDescriptionBase jobDescriptionBase,
            GetLogedUserProfile loggedUserProfile,
            ILoggerService logger)
        {
            _jobDescriptionBase = jobDescriptionBase;
            _loggedUserProfile = loggedUserProfile;
            _logger = logger;
        }

        [HttpPost("generate")]
        [ProducesResponseType(typeof(JobDescriptionApiResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<JobDescriptionApiResponse>> Generate(
            [FromBody] GenerateJobDescriptionRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var dto = new JobDescriptionGenerateDto
                {
                    ExternalJobId = request.ExternalJobId,
                    CompanyId = request.CompanyId,
                    DepartmentId = request.DepartmentId,
                    DesignationId = request.DesignationId,
                    JobTitle = request.JobTitle,
                    SectionId = request.SectionId,
                    CriticalSkillIds = request.CriticalSkillIds,
                    SoftSkillIds = request.SoftSkillIds,
                    OptionalSkillIds = request.OptionalSkillIds,
                    ExperienceMin = request.ExperienceMin,
                    ExperienceMax = request.ExperienceMax,
                    Qualification = request.Qualification,
                    LocationId = request.LocationId,
                    EmploymentType = request.EmploymentType,
                    WorkMode = request.WorkMode,
                    AdditionalInstructions = request.AdditionalInstructions,
                    CreatedBy = _loggedUserProfile.GetUserId()
                };

                var result = await _jobDescriptionBase.GenerateAsync(dto, cancellationToken);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                await _logger.Add("Job description API configuration not found", ex.Message);
                return NotFound(new { message = ex.Message });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return StatusCode(499);
            }
            catch (TaskCanceledException ex)
            {
                await _logger.Add("Job description API timeout", ex.Message);
                return StatusCode(StatusCodes.Status504GatewayTimeout,
                    new { message = "The job description provider timed out." });
            }
            catch (HttpRequestException ex)
            {
                await _logger.Add("Job description provider error", ex.Message);
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "The job description provider could not complete the request." });
            }
            catch (InvalidOperationException ex)
            {
                await _logger.Add("Invalid job description provider response", ex.Message);
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await _logger.Add("Job description generation failed", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An unexpected error occurred while generating the job description." });
            }
        }
    }
}
