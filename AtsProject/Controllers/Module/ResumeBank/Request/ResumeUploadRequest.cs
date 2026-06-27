using Microsoft.AspNetCore.Http;
namespace AtsProject.Controllers.Module.ResumeBank.Request
{
    public class ResumeUploadRequest
    {
        public IFormFile File {  get; set; }
    }
}
