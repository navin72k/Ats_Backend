using AtsProject.Configuration;
using AtsProject.Controllers.Module.ResumeParser.Request;
using BaseApplication.ResumeParser;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AtsProject.Controllers.Module.ResumeParser
{
    [Route("api/v1/resumes")]
    public sealed class ResumeParserController : BaseController
    {
        private readonly ResumeParserBase _resumeParserBase;
        private readonly ILoggerService _logger;

        public ResumeParserController(
            ResumeParserBase resumeParserBase,
            ILoggerService logger)
        {
            _resumeParserBase = resumeParserBase;
            _logger = logger;
        }

        [HttpPost("parse")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(JsonElement), StatusCodes.Status200OK)]
        public async Task<ActionResult<JsonElement>> Parse(
            [FromForm] ParseResumeRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await using var fileStream = request.File.OpenReadStream();
                var dto = new ResumeParseDto
                {
                    FileStream = fileStream,
                    FileName = Path.GetFileName(request.File.FileName),
                    ContentType = request.File.ContentType,
                    FileLength = request.File.Length,
                    Language = request.Language,
                    IncludeRawText = request.IncludeRawText
                };

                var result = await _resumeParserBase.ParseAsync(dto, cancellationToken);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ResumeFileTooLargeException ex)
            {
                return StatusCode(StatusCodes.Status413PayloadTooLarge,
                    new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                await _logger.Add("Resume parser API configuration not found", ex.Message);
                return NotFound(new { message = ex.Message });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return StatusCode(499);
            }
            catch (TaskCanceledException ex)
            {
                await _logger.Add("Resume parser API timeout", ex.Message);
                return StatusCode(StatusCodes.Status504GatewayTimeout,
                    new { message = "The resume parser provider timed out." });
            }
            catch (HttpRequestException ex)
            {
                await _logger.Add("Resume parser provider error", ex.Message);
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "The resume parser provider could not complete the request." });
            }
            catch (JsonException ex)
            {
                await _logger.Add("Invalid resume parser response", ex.Message);
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "The resume parser provider returned invalid JSON." });
            }
            catch (InvalidOperationException ex)
            {
                await _logger.Add("Invalid resume parser configuration", ex.Message);
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await _logger.Add("Resume parsing failed", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An unexpected error occurred while parsing the resume." });
            }
        }
    }
}
