using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BusinessService.IService
{
    public interface IResumeService
    {
        Task<IEnumerable<ResumeUploadDto>> GetAllResume();
        Task<IEnumerable<ResumeUploadDto>> GetPendingResume();
        Task<ResumeUploadDto> GetResumeById(int id);
        Task<ResponseMessage> UploadResume(List<ResumeUploadDto> resumeUploads,string empid);
        Task<ResponseMessage> UpdateResume(List<ResumeUploadDto> resumeUploads,string empid);
        Task<ResponseMessage> DeleteResumes(List<ResumeUploadDto> resumeUploads);
    }
}
