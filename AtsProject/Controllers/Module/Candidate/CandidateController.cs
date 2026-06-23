using AtsProject.Configuration;
using AtsProject.Controllers.Module.Candidate.Response;
using AutoMapper;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace AtsProject.Controllers.Module.Candidate
{
    [Route("api/Candidates")]
    [ApiController]
    public class CandidateController : BaseController
    {
        private readonly ICandidateService _candidateService;
        private readonly IMapper _mapper;
        private readonly ILoggerService _loggerService;
        public CandidateController(ICandidateService candidateService, IMapper mapper, ILoggerService loggerService) 
        {
            _candidateService= candidateService;
            _mapper= mapper;
            _loggerService= loggerService;
        }
        public async Task<ActionResult<IEnumerable<CandidateResponse>>> GetCandidates()
        {
            try
            {
                await _loggerService.Add("Fetching data from db");
                var result = await _candidateService.GetAllCandidateAsync();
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

        public async Task<ActionResult<CandidateResponse>> GetCandidateById(string cid)
        {
            try
            {
                await _loggerService.Add("Fetching data from db");
                var result = await _candidateService.GetCandiateByIdAsync(cid);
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
    }
}
