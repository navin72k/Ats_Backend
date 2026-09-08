using AtsProject.Configuration;
using AtsProject.Controllers.Module.InterviewSchedule.Request;
using AtsProject.Controllers.Module.InterviewSchedule.Response;
using AutoMapper;
using BaseApplication.InterviewSchedule;
using BaseApplication.ProfileData;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using Microsoft.AspNetCore.Mvc;
namespace AtsProject.Controllers.Module.InterviewSchedule
{
    [Route("InterviewSchedule")]
    [ApiController]
    public class InterviewScheduleController : BaseController
    {
        private readonly InterviewScheduleBase _interviewScheduleBase;
        private readonly ILoggerService _logger;
        private readonly IMapper _mapper;
        private readonly GetLogedUserProfile _getLogedUser;
        public InterviewScheduleController(InterviewScheduleBase interviewScheduleBase, ILoggerService loggerService, IMapper mapper, GetLogedUserProfile getLogedUserProfile)
        {
            _interviewScheduleBase = interviewScheduleBase;
            _logger = loggerService;
            _mapper=mapper;
            _getLogedUser= getLogedUserProfile;
        }
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllScheduledInterview()
        {
            try
            {
                await _logger.Add("Fetching all Job Application");
                var data = await _interviewScheduleBase.GetAllInterviewScheduleBase();
                if (data == null && !data.Any())
                {
                    await _logger.Add("Get Scheduled Interview Api not found data");
                    return NotFound(data);
                }
                await _logger.Add("Get Scheduled Interview Api Retrive Data Successfully");
                var mappedData = _mapper.Map<IEnumerable<InterviewScheduleResponse>>(data);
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
        public async Task<IActionResult> GetAllScheduledInterviewById(int id)
        {
            try
            {
                await _logger.Add("Fetching all Job Application");
                var empid = _getLogedUser.GetUserId()??"0";
                var data = await _interviewScheduleBase.GetInterviewScheduleByIdBase(id);
                if (data == null)
                {
                    await _logger.Add("Get Scheduled Interview Api not found data");
                    return NotFound(data);
                }
                await _logger.Add("Get Scheduled Interview Api Retrive Data Successfully");
                var mappedData = _mapper.Map<InterviewScheduleResponse>(data);
                if (mappedData != null)
                {
                    mappedData.EnableResponse = mappedData.Interviewerid == Convert .ToInt32(empid) && (mappedData.ScheduledStatus ==1|| mappedData.ScheduledStatus == 2)? true : false;
                }
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetPendingInterview")]
        public async Task<IActionResult> GetAllPendingScheduledInterview()
        {
            try
            {
                await _logger.Add("Fetching all Job Application");
                var data = await _interviewScheduleBase.GetInterviewSchedulePendingBase();
                if (data == null && !data.Any())
                {
                    await _logger.Add("Get Scheduled Interview Api not found data");
                    return NotFound(data);
                }
                await _logger.Add("Get Scheduled Interview Api Retrive Data Successfully");
                var mappedData = _mapper.Map<IEnumerable<InterviewScheduleResponse>>(data);
                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetScheduledInterviewDetails")]
        public async Task<IActionResult> GetAllScheduledInterviewDetails()
        {
            try
            {
                await _logger.Add("Fetching all Job Application");
                var data = await _interviewScheduleBase.GetInterviewScheduledBase();
                if (data == null && !data.Any())
                {
                    await _logger.Add("Get Scheduled Interview Api not found data");
                    return NotFound(data);
                }
                await _logger.Add("Get Scheduled Interview Api Retrive Data Successfully");
                var mappedData = _mapper.Map<IEnumerable<InterviewScheduleResponse>>(data);
                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        [Route("AddInterview")]
        public async Task<IActionResult> ScheudleInterview([FromBody]InterviewSchedulePostRequest interviewSchedulePost)
        {
            try
            {
                if(interviewSchedulePost == null)
                {
                    await _logger.Add("No data found to add");
                    return NotFound("Please fill data");
                }
                var Authority = _getLogedUser.GetUserId();
                var mappeddata = _mapper.Map<InterviewScheduleDto>(interviewSchedulePost);
                mappeddata.CreatedBy = Authority;
                mappeddata.CreatedDate = DateTime.Now;
                mappeddata.ScheduledStatus = 1;
                var result = await _interviewScheduleBase.AddInterviewScheduleBase(mappeddata);
                if (result.IsSuccess)
                {
                    await _logger.Add("Data added successfully");
                    return Ok(result);
                }
                await _logger.Add("Some thing went wrong");
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("UpdateInterview")]
        public async Task<IActionResult> UpdateScheduledInterview([FromBody] InterviewSchedulePutRequest interviewSchedulePutRequest)
        {
            try
            {
                if (interviewSchedulePutRequest == null)
                {
                    await _logger.Add("No data found to update");
                    return NotFound("Please fill data");
                }
                var Authority = _getLogedUser.GetUserId();
                var mappedData = _mapper.Map<InterviewScheduleDto>(interviewSchedulePutRequest);
                mappedData.ModifiedBy = Authority;
                mappedData.ModifiedDate = DateTime.Now;

                var result = await _interviewScheduleBase.UpdateInterviewScheduleBase(mappedData);

                if (result.IsSuccess)
                {
                    await _logger.Add("Interview updated successfully");
                    return Ok(result);
                }

                await _logger.Add(result.Message);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                await _logger.Add("Api returning status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        [Route("DeleteInterview")]
        public async Task<IActionResult> DeleteInterview(int id)
        {
            try
            {
                if (id <= 0)
                {
                    await _logger.Add("Interview Id is required");
                    return BadRequest("Interview Id is required");
                }

                var result = await _interviewScheduleBase.DeleteInterviewScheduleBase(id);

                if (result.IsSuccess)
                {
                    await _logger.Add("Interview deleted successfully");
                    return Ok(result);
                }

                await _logger.Add(result.Message);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                await _logger.Add("Api returning status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("SubmitInterviewerResponse")]
        public async Task<IActionResult> InterviewerResponse([FromBody] InterviewerResponseRequest interviewerResponseRequest)
        {
            try
            {
                if (interviewerResponseRequest == null)
                {
                    await _logger.Add("No data found to submit");
                    return NotFound("Please fill data");
                }
                var result = await _interviewScheduleBase.SubmitInterviewerResponseBase(interviewerResponseRequest.CandidateId, interviewerResponseRequest.JobCode, interviewerResponseRequest.InterviewerComments, interviewerResponseRequest.InterviewStatus);
                if (result.IsSuccess)
                {
                    await _logger.Add("Interview deleted successfully");
                    return Ok(result);
                }

                await _logger.Add(result.Message);
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _logger.Add($"Api returning status code 500 internal server error ", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
