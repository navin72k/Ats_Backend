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
        Task<ResponseMessage> AddCandidateAsync(CandidateDto candidateDto);
        Task<ResponseMessage> UpdateCandidateAsync(CandidateDto candidateDto);
        Task<ResponseMessage> DeleteCandidateAsync(string id);
        Task<ResponseMessage> RegisterNewCandidate(CandidateRegistrationDto candidateRegistration);
        Task<UserCredentials> GetCandidateCredentialsAsync(string emailid);
        Task<CandidateRegistrationDto> GetCandidateRegistrationAsync(string emailid);
    }
}
