using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BusinessService.IService
{
    public interface ICandidateService
    {
        Task<IEnumerable<CandidateDto>> GetAllCandidateAsync();
        Task<CandidateDto> GetCandiateByIdAsync(string id);
        Task<ResponseMessage> AddCandidateAsync(CandidateDto candidateDto,string userid);
        Task<ResponseMessage> UpdateCandidateAsync(CandidateDto candidateDto,string userid);
        Task<ResponseMessage> DeleteCandidateAsync(string id);
        Task<ResponseMessage> RegisterNewCandidate(CandidateRegistrationDto candidateRegistration);
        Task<UserCredentials> GetCandidateCredentialsAsync(string emailid);
        Task<CandidateRegistrationDto> GetCandidateRegistrationAsync(string emailid);
        Task<IEnumerable<CandidateDto>> GetUnassignedCandidateAsync(int? jobid);
        Task<IEnumerable<CandidateDto>> GetCandidateByJobIdAsync(int? JobId);
    }
}
