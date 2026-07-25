using BaseApplication.ItemList;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using BusinessService.Service;
using System.Text.Json.Serialization;

namespace BaseApplication.Candidate
{
    public class CandidateBase
    {
        private readonly ICandidateService _candidateService;
        private readonly ItemListBase _itemListBase;
        private readonly IJobApplicationService _jobApplicationService;
        public CandidateBase(
            ICandidateService candidateService,
            ItemListBase itemListBase, IJobApplicationService jobApplicationService)
        {
            _candidateService = candidateService;
            _itemListBase = itemListBase;
            _jobApplicationService= jobApplicationService;
        }

        #region Candidate CRUD

        public async Task<IEnumerable<CandidateDto>> GetAllCandidateBase()
        {
            var candidateData = await _candidateService.GetAllCandidateAsync();

            if (candidateData == null || !candidateData.Any())
                return Enumerable.Empty<CandidateDto>();

            var mappedData = candidateData.Select(cn =>
            {
                cn.CANDIDATE_STATUS = cn.CANDIDATE_STATUS switch
                {
                    "A" => "Approved",
                    "R" => "Rejected",
                    "0" => "Stagged",
                    "1" => "Inprogress",
                    "2" => "Shortlist",
                    "3" => "Reject",
                    "4" => "Interview",
                    "5" => "HR Process",
                    "6" => "Offer Letter Release",
                    "7" => "Waiting For Approval",
                    "8" => "Approved",
                    "9" => "Offer Letter Sent",
                    "10" => "Offer Letter Accepted",
                    "11" => "Offer Letter Rejected",
                    "12" => "Joined",
                    _ => "Pending"
                };
                return cn;
            });

            return mappedData;
        }

        public async Task<CandidateDto> GetCandiateByIdBase(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return new CandidateDto();

            var candidate = await _candidateService.GetCandiateByIdAsync(id);

            return candidate;
        }

        public async Task<ResponseMessage> AddCandidateBase(
            CandidateDto candidateDto,
            string userId)
        {
            if (candidateDto == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Candidate data is required."
                };
            }

            return await _candidateService.AddCandidateAsync(candidateDto, userId);
        }

        public async Task<ResponseMessage> UpdateCandidateBase(
            CandidateDto candidateDto,
            string userId)
        {
            if (candidateDto == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Candidate data is required."
                };
            }

            return await _candidateService.UpdateCandidateAsync(candidateDto, userId);
        }

        public async Task<ResponseMessage> DeleteCandidateBase(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Candidate Id is required."
                };
            }

            return await _candidateService.DeleteCandidateAsync(id);
        }

        public async Task<IEnumerable<CandidateDto>> GetUnassignedCandidateBase(int? JobId)
        {
            var candidateData = await _candidateService.GetUnassignedCandidateAsync(JobId);

            if (candidateData == null || !candidateData.Any())
                return Enumerable.Empty<CandidateDto>();
            var jobapplicationlist = await _jobApplicationService.GetJobApplicationByJobId(JobId);
            var filteredCandidates = candidateData
                   .Where(cd => !jobapplicationlist.Any(jpa =>
                       jpa.JobId == cd.JOB_ID &&
                       jpa.JobCode == cd.JOB_CODE &&
                       jpa.CandidateId == cd.CID))
                   .ToList();
            var mappedData = filteredCandidates.Select(cn =>
            {
                cn.CANDIDATE_STATUS = cn.CANDIDATE_STATUS switch
                {
                    "A" => "Approved",
                    "R" => "Rejected",
                    _ => "Pending"
                };

                return cn;
            });

            return mappedData;
        }

        public async Task<IEnumerable<CandidateDto>> GetCandidateByJobIdBase(int? JobId)
        {
            var candidateData = await _candidateService.GetCandidateByJobIdAsync(JobId);

            if (candidateData == null || !candidateData.Any())
                return Enumerable.Empty<CandidateDto>();

            var mappedData = candidateData.Select(cn =>
            {
                cn.CANDIDATE_STATUS = cn.CANDIDATE_STATUS switch
                {
                    "A" => "Approved",
                    "R" => "Rejected",
                    _ => "Pending"
                };

                return cn;
            });

            return mappedData;
        }
        #endregion

        #region Candidate Registration

        public async Task<ResponseMessage> RegisterNewCandidateBase(
            CandidateRegistrationDto candidateRegistration)
        {
            if (candidateRegistration == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Registration data is required."
                };
            }

            return await _candidateService.RegisterNewCandidate(candidateRegistration);
        }

        public async Task<UserCredentials> GetCandidateCredentialsBase(string emailId)
        {
            if (string.IsNullOrWhiteSpace(emailId))
                return new UserCredentials();

            return await _candidateService.GetCandidateCredentialsAsync(emailId);
        }

        public async Task<CandidateRegistrationDto> GetCandidateRegistrationBase(string emailId)
        {
            if (string.IsNullOrWhiteSpace(emailId))
                return new CandidateRegistrationDto();

            return await _candidateService.GetCandidateRegistrationAsync(emailId);
        }

        #endregion
    }
}