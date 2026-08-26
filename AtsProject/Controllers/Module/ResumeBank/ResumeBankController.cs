using AtsProject.Configuration;
using AtsProject.Controllers.Module.ResumeBank.Request;
using AtsProject.Controllers.Module.ResumeBank.Response;
using AtsProject.Services.DocumentConversion;
using AutoMapper;
using BaseApplication.FileStorage;
using BaseApplication.ProfileData;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using static BaseApplication.FileStorage.FileConstants;
namespace AtsProject.Controllers.Module.ResumeBank
{
    [Route("api/ResumeBank")]
    [ApiController]
    public class ResumeBankController : BaseController
    {
        private readonly IResumeService _resumeService;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ILoggerService _logger;
        private readonly GetLogedUserProfile _getLogedUserProfile;
        private readonly IResumeDocumentConverter _documentConverter;

        public ResumeBankController(
            IResumeService resumeService,
            IMapper mapper,
            IFileService fileService,
            ILoggerService logger,
            GetLogedUserProfile getLogedUserProfile,
            IResumeDocumentConverter documentConverter)
        {
            _resumeService = resumeService;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
            _getLogedUserProfile = getLogedUserProfile;
            _documentConverter = documentConverter;
        }
        [HttpGet]
        [Route("GetAllResumes")]
        public async Task<ActionResult> GetAllResumes()
        {
            try
            {
                await _logger.Add("Fetching data from database");
                var result =await _resumeService.GetAllResume();
                if(result!=null || result.Count() > 0)
                {
                    await _logger.Add("Data Fetched Successfully");
                    var mappedData = _mapper.Map<IEnumerable<ResumeUploadResponse>>(result);
                    return Ok(mappedData);
                }
                await _logger.Add("Api not get data");
                return BadRequest(new List<ResumeUploadResponse>());
            }
            catch(Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetPendingResume")]
        public async Task<ActionResult> GetAllPedingResume()
        {
            try
            {
                await _logger.Add("Fetching data from database");
                var result = await _resumeService.GetPendingResume();
                if (result != null || result.Count() > 0)
                {
                    await _logger.Add("Data Fetched Successfully");
                    var mappedData = _mapper.Map<IEnumerable<ResumeUploadResponse>>(result);
                    return Ok(mappedData);
                }
                await _logger.Add("Api not get data");
                return BadRequest(new List<ResumeUploadResponse>());
            }
            catch (Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetResumeById")]
        public async Task<ActionResult> GetResumeById(int id)
        {
            try
            {
                await _logger.Add("Fetching data from database");
                var result = await _resumeService.GetResumeById(id);
                if (result != null)
                {
                    await _logger.Add("Data Fetched Successfully");
                    var mappedData = _mapper.Map<ResumeUploadResponse>(result);
                    return Ok(mappedData);
                }
                await _logger.Add("Api not get data");
                return BadRequest(new ResumeUploadResponse());
            }
            catch (Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        [Route("AddResumes")]
        public async Task<ActionResult> AddResumes([FromForm]ResumeUploadRequest resumeUploadRequest)
        {
            try
            {
                await _logger.Add("File extracting....");
                if (resumeUploadRequest?.File == null || resumeUploadRequest.File.Length == 0)
                {
                    return NotFound("File not found please upload correct file");
                }

                var uploadedFile = resumeUploadRequest.File;
                var fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
                var bulkResumeUpload = new List<ResumeUploadDto>();

                if (fileExtension is ".pdf" or ".doc" or ".docx")
                {
                    await _logger.Add("File Extracted successfully....");
                    await AddResumeFileAsync(uploadedFile, bulkResumeUpload);
                    var savedResponse = await _resumeService.UploadResume(
                        bulkResumeUpload,
                        _getLogedUserProfile.GetUserId());
                    return Ok(savedResponse);
                }

                if (fileExtension == ".zip")
                {
                    using var zipStream = uploadedFile.OpenReadStream();
                    using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read);

                    foreach (var entry in archive.Entries)
                    {
                        if (string.IsNullOrWhiteSpace(entry.Name) || entry.Length == 0)
                        {
                            continue;
                        }

                        var entryExtension = Path.GetExtension(entry.Name).ToLowerInvariant();
                        if (entryExtension is not (".pdf" or ".doc" or ".docx"))
                        {
                            await _logger.Add($"Skipped unsupported resume file: {entry.Name}");
                            continue;
                        }

                        await using var entryStream = entry.Open();
                        using var memoryStream = new MemoryStream();
                        await entryStream.CopyToAsync(memoryStream);
                        memoryStream.Position = 0;

                        var formFile = new FormFile(
                            memoryStream,
                            0,
                            memoryStream.Length,
                            "file",
                            entry.Name)
                        {
                            Headers = new HeaderDictionary(),
                            ContentType = GetContentType(entryExtension)
                        };

                        await AddResumeFileAsync(formFile, bulkResumeUpload);
                    }

                    if (bulkResumeUpload.Count == 0)
                    {
                        return BadRequest("ZIP file does not contain any PDF, DOC, or DOCX resumes.");
                    }

                    var savedResponse = await _resumeService.UploadResume(
                        bulkResumeUpload,
                        _getLogedUserProfile.GetUserId());
                    return Ok(savedResponse);
                }

                return BadRequest("Only PDF, DOC, DOCX, and ZIP files are supported.");
            }
            catch(Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        private async Task AddResumeFileAsync(
            IFormFile sourceFile,
            ICollection<ResumeUploadDto> resumes)
        {
            var extension = Path.GetExtension(sourceFile.FileName).ToLowerInvariant();
            IFormFile fileToSave = sourceFile;
            MemoryStream? pdfStream = null;

            try
            {
                if (extension is ".doc" or ".docx")
                {
                    using var wordStream = sourceFile.OpenReadStream();
                    var pdfBytes = _documentConverter.ConvertWordToPdf(wordStream);
                    pdfStream = new MemoryStream(pdfBytes);

                    fileToSave = new FormFile(
                        pdfStream,
                        0,
                        pdfStream.Length,
                        "file",
                        $"{Path.GetFileNameWithoutExtension(sourceFile.FileName)}.pdf")
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "application/pdf"
                    };
                }

                var result = await _fileService.WriteFileAsync(fileToSave, Folders.Resumes);
                resumes.Add(new ResumeUploadDto
                {
                    Id = 0,
                    ResumeName = result.FileName,
                    StoragePath = result.FilePath,
                    OriginalFileNAME = fileToSave.FileName,
                    R_Status = "U"
                });
            }
            finally
            {
                pdfStream?.Dispose();
            }
        }

        private static string GetContentType(string extension) => extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/octet-stream"
        };
        [HttpPut]
        [Route("UpdateResumeStatus")]
        public async Task<ActionResult> UpdateResumeStatus(List<int?> id)
        {
            try
            {
                var response = await _resumeService.UpdateResume(id, _getLogedUserProfile.GetUserId());
                return Ok(response);
            }
            catch(Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        [Route("ClreaResumes")]
        public async Task<ActionResult> ClearResume(List<int?> Id)
        {
            try
            {
                var response = await _resumeService.DeleteResumes(Id);
                return Ok(response);
            }
            catch(Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("DownloadResume")]
        public async Task<ActionResult> DownloadResume(string savedname)
        {
            try
            {
                var fileByte = await _fileService.ReadFileAsync(Folders.Resumes, savedname);

                var contentType = "application/octet-stream"; // generic binary
                return File(fileByte, contentType, savedname); // returns file to client
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(ex.Message); // 404 - file doesn't exist
            }
            catch (Exception ex)
            {
                await _logger.Add("Get Resume Api returning status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

    }
}
