using AtsProject.Configuration;
using AtsProject.Controllers.Module.ResumeBank.Request;
using AtsProject.Controllers.Module.ResumeBank.Response;
using AutoMapper;
using BaseApplication.FileStorage;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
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
        public ResumeBankController(IResumeService resumeService, IMapper mapper, IFileService fileService, ILoggerService logger)
        {
            _resumeService = resumeService;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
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
                if(resumeUploadRequest?.File==null || resumeUploadRequest?.File.Length == 0)
                {
                    return NotFound("File not found please upload correct file");

                }
                var Upldfile= resumeUploadRequest?.File;
                var fileextension = Path.GetExtension(Upldfile.FileName).ToLower();
                var savedResumes = new List<FileUploadResponse>();
                string Originalfilename = "", SavedPath = "", SavedFileName = "";
                if(fileextension==".pdf" || fileextension == ".docx")
                {
                    await _logger.Add("File Extracted successfully....");
                    var result = await _fileService.WriteFileAsync(Upldfile, Folders.Resumes);
                    savedResumes.Add(result);
                }
                else if(fileextension== ".zip")
                {
                    using(var ZipStream= Upldfile.OpenReadStream())
                        using(var archive=new ZipArchive(ZipStream, ZipArchiveMode.Read))
                    {
                        foreach(var entry in archive.Entries)
                        {
                            if (!string.IsNullOrEmpty(entry.Name)) continue;
                            var entryExtension= Path.GetExtension(entry.Name).ToLower();
                            if(entryExtension==".pdf"|| entryExtension == ".docs")
                            {
                                using(var entryStream = entry.Open())
                                {
                                    var ms = new MemoryStream();
                                    await entryStream.CopyToAsync(ms);
                                    ms.Position = 0; // Reset stream pointer to beginning

                                    var mockFormFile = new FormFile(ms, 0, ms.Length, "file", entry.Name)
                                    {
                                        Headers = new HeaderDictionary(),
                                        ContentType = entryExtension == ".pdf" ? "application/pdf" : "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                                    };

                                    var response = await _fileService.WriteFileAsync(mockFormFile, Folders.Resumes);
                                    savedResumes.Add(response);
                                }
                            }
                            else
                            {
                                await _logger.Add("Skipped all file which have not .pdf or .docx extension");
                                
                            }
                        }
                    }
                }
                else
                {
                    return BadRequest("Bad extension");
                }
                return Ok(new { message = "Processed successfully." });
            }
            catch(Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
