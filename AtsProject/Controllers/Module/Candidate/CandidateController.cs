using AtsProject.Configuration;
using AtsProject.Controllers.Module.Candidate.Request;
using AtsProject.Controllers.Module.Candidate.Response;
using AutoMapper;
using BaseApplication.Candidate;
using BaseApplication.ProfileData;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace AtsProject.Controllers.Module.Candidate
{
    [Route("api/Candidates")]
    [ApiController]
    public class CandidateController : BaseController
    {
        private readonly CandidateBase _candidateBase;
        private readonly IMapper _mapper;
        private readonly ILoggerService _loggerService;
        private readonly GetLogedUserProfile _getLogedUserProfile;
        public CandidateController(CandidateBase candidatebase, IMapper mapper, ILoggerService loggerService, GetLogedUserProfile getLogedUserProfile) 
        {
            _candidateBase = candidatebase;
            _mapper= mapper;
            _loggerService= loggerService;
            _getLogedUserProfile= getLogedUserProfile;
        }
        [HttpGet]
        [Route("GetAllCandidates")]
        public async Task<ActionResult<IEnumerable<CandidateResponse>>> GetCandidates()
        {
            try
            {
                await _loggerService.Add("Fetching data from db");
                var result = await _candidateBase.GetAllCandidateBase();
                if (result == null || result.Count() == 0)
                {
                    await _loggerService.Add("Records not found");
                    return NotFound(new CandidateResponse());
                }
                
                var mappedCandidates = _mapper.Map<IEnumerable<CandidateResponse>>(result);
                await _loggerService.Add("Fetching data successfully");
                return Ok(mappedCandidates);
            }
            catch(Exception ex)
            {
                await _loggerService.Add("Candidate Api Returning status code 500 (Internal server error)", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetCandidateById")]
        public async Task<ActionResult<CandidateResponse>> GetCandidateById(string cid)
        {
            try
            {
                await _loggerService.Add("Fetching data from db");
                var result = await _candidateBase.GetCandiateByIdBase(cid);
                if (result == null)
                {
                    await _loggerService.Add("Record not found");
                    return NotFound(new CandidateResponse());
                }
                
                var mappedCandidates = _mapper.Map<CandidateResponse>(result);
                await _loggerService.Add("Fetching data successfully");
                return Ok(mappedCandidates);
            }
            catch (Exception ex)
            {
                await _loggerService.Add("Candidate Api Returning status code 500 (Internal server error)", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        [Route("AddCandidate")]
        public async Task<ActionResult<ResponseMessage>>AddCandidate(CandidatePostRequest candidatePost)
        {
            try
            {
                if(candidatePost == null)
                {
                    await _loggerService.Add("No data found");
                    return NotFound("No data found");
                }
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                var loggedInEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                
                var mappedData = _mapper.Map<CandidateDto>(candidatePost);

                if (userRole == "4")
                {
                    mappedData.RegistrationKey =Convert.ToInt32(_getLogedUserProfile.GetUserId());
                }
                var result = await _candidateBase.AddCandidateBase(mappedData,_getLogedUserProfile.GetUserId());
                if (result.IsSuccess)
                {
                    await _loggerService.Add("Candidate added successfully");
                    return Ok(result);
                }
                await _loggerService.Add("Api gettign some issue",result.Message);
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _loggerService.Add("Candidate Api Returning status code 500 (Internal server error)", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("UpdateCandidate")]
        public async Task<ActionResult<ResponseMessage>>UpdateCandidate(CandidatePuttRequest candidatePutt)
        {
            try
            {
                if (candidatePutt == null)
                {
                    await _loggerService.Add("No data found");
                    return NotFound("No data found");
                }
                var mappedData = _mapper.Map<CandidateDto>(candidatePutt);
                var result = await _candidateBase.UpdateCandidateBase(mappedData,_getLogedUserProfile.GetUserId());
                if (result.IsSuccess)
                {
                    await _loggerService.Add("Candidate Updated successfully");
                    return Ok(result);
                }
                await _loggerService.Add("Api gettign some issue", result.Message);
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _loggerService.Add("Candidate Api Returning status code 500 (Internal server error)", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        [Route("DeleteCandidate")]
        public async Task<ActionResult<ResponseMessage>>DeleteCandidate(string cid)
        {
            try
            {
                if (cid == null) return NotFound("Please pass id");
                var result = await _candidateBase.DeleteCandidateBase(cid);
                if (result.IsSuccess)
                {
                    await _loggerService.Add("Candidate Deleted successfully");
                    return Ok(result);
                }
                await _loggerService.Add("Api gettign some issue", result.Message);
                return BadRequest(result);
            }
            catch(Exception ex)
            {
                await _loggerService.Add("Candidate Api Returning status code 500 (Internal server error)", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetUnassignedCandidate")]
        public async Task<ActionResult<IEnumerable<CandidateResponse>>> GetUnassignedCandidate(int? Jobid)
        {
            try
            {
                await _loggerService.Add("Fetching Unassigned Candidate from Db");
                var result = await _candidateBase.GetUnassignedCandidateBase(Jobid);
                if (result == null || result.Count() == 0)
                {
                    await _loggerService.Add("Records not found");
                    return NotFound(new CandidateResponse());
                }

                var mappedCandidates = _mapper.Map<IEnumerable<CandidateResponse>>(result);
                await _loggerService.Add("Fetching data successfully");
                return Ok(mappedCandidates);
            }
            catch (Exception ex)
            {
                await _loggerService.Add("Candidate Api Returning status code 500 (Internal server error)", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetCandidateByJobId")]
        public async Task<ActionResult<IEnumerable<CandidateResponse>>> GetCandidateByJobId(int? Jobid)
        {
            try
            {
                await _loggerService.Add("Fetching Candidate By Job Id from Db");
                var result = await _candidateBase.GetCandidateByJobIdBase(Jobid);
                if (result == null || result.Count() == 0)
                {
                    await _loggerService.Add("Records not found");
                    return NotFound(new CandidateResponse());
                }

                var mappedCandidates = _mapper.Map<IEnumerable<CandidateResponse>>(result);
                await _loggerService.Add("Fetching data successfully");
                return Ok(mappedCandidates);
            }
            catch (Exception ex)
            {
                await _loggerService.Add("Candidate Api Returning status code 500 (Internal server error)", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
