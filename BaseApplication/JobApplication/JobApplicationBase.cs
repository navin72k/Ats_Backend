using ApplicationGate.Entities;
using BaseApplication.ItemList;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.NonEntity;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
namespace BaseApplication.JobApplication
{
    public class JobApplicationBase
    {
        private readonly IJobApplicationService _jobApplicationService;
        private readonly IJobPostingService _jobPostingService;
        private readonly ICandidateService _candidateService;
        private readonly IitemListService _iitemListService;
        private readonly ItemListBase _itemList;
        private readonly IInterviewScheduleService _interviewScheduleService;
        private readonly IInterviewConfigurationService _interviewConfigurationService;
        public JobApplicationBase(IJobApplicationService jobApplicationService, IJobPostingService jobPostingService, 
            ICandidateService candidateService, IitemListService iitemListService, ItemListBase itemListBase,
            IInterviewScheduleService interviewScheduleService, IInterviewConfigurationService interviewConfigurationService)
        {
            _jobApplicationService = jobApplicationService;
            _jobPostingService = jobPostingService;
            _candidateService = candidateService;
            _iitemListService = iitemListService;
            _itemList= itemListBase;
            _interviewScheduleService = interviewScheduleService;
            _interviewConfigurationService = interviewConfigurationService;
        }
        public async Task<IEnumerable<JobApplicationDto>> GetJobApplicationBase()
        {
            var jobappication = await _jobApplicationService.GetJobApplicationAsync();
            if(jobappication!=null&& jobappication.Any())
            {
                var itemlist = await _itemList.GetListByListId("HrProcess");
                var mappeddata = from ja in jobappication
                                 join Item in itemlist
                                 on ja.Status equals Item.id
                                 select new JobApplicationDto
                                 {
                                     JobApplicationId=ja.JobApplicationId,
                                     JobId=ja.JobId,
                                     JobCode=ja.JobCode,
                                     CandidateId = ja.CandidateId,
                                     ResumeScore = ja.ResumeScore,
                                     FinalInterviewScore = ja.FinalInterviewScore,
                                     Status=Item.Name,
                                     AppliedDate = ja.AppliedDate,
                                     CreatedDate = ja.CreatedDate,
                                     UpdatedDate = ja.UpdatedDate,
                                     CreatedBy = ja.CreatedBy,
                                     UpdatedBy = ja.UpdatedBy,
                                 };
                return mappeddata;
            }
            return jobappication;
        }
        public async Task<JobApplicationDto> GetJobApplicationByIdBase(int? id)
        {
            var jobappication = await _jobApplicationService.GetJobApplicationByIdAsync(id);
            return jobappication;
        }
        public async Task<List<ResponseMessage>> AddJobApplicationBase(int JobId, List<string> CandidateId,string createdby)
        {
            List<ResponseMessage> responseMessage = new List<ResponseMessage>();

            var jobdata = await _jobPostingService.GetJobPostingById(JobId);

            if (jobdata == null)
            {
                responseMessage.Add(new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Job data not found."
                });

                return responseMessage;
            }

            if (CandidateId == null || !CandidateId.Any())
            {
                responseMessage.Add(new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "No candidates selected."
                });

                return responseMessage;
            }

            foreach (var cid in CandidateId)
            {
                if (cid==null)
                    continue;

                var candidateData = await _candidateService.GetCandiateByIdAsync(cid);

                if (candidateData == null)
                {
                    responseMessage.Add(new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = $"Candidate with ID {cid} not found."
                    });

                    continue;
                }

                var joapplicationdata = await _jobApplicationService.GetJobApplicationByJobId(jobdata.Id);
                if(joapplicationdata.Any(x => x.CandidateId == candidateData.CID))
                {
                    responseMessage.Add(new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = $"Job Application Already Exists."
                    });

                    continue;
                }
                JobApplicationDto jobApplication = new JobApplicationDto
                {
                    JobId = jobdata.Id,
                    JobCode = jobdata.JOB_CODE,
                    CandidateId = candidateData.CID,
                    ResumeScore = 0,
                    FinalInterviewScore = 0,
                    Status = "0",
                    AppliedDate = DateTime.Now,   
                    CreatedDate = DateTime.Now,
                    CreatedBy = createdby
                };

                var response = await _jobApplicationService.AddJobApplicationAsync(jobApplication);
                if (response.IsSuccess)
                {
                    candidateData.CANDIDATE_STATUS = "0";
                    candidateData.JOB_CODE= jobdata.JOB_CODE;
                    candidateData.JOB_ID = jobdata.Id;
                    await _candidateService.UpdateCandidateAsync(candidateData, createdby);
                }
                responseMessage.Add(response);
            }

            return responseMessage;
        }
        public async Task<ResponseMessage> UpdateJobApplicationBase(JobApplicationDto jobApplicationDto)
        {
            var existingJobApplication = await _jobApplicationService
                .GetJobApplicationByIdAsync(jobApplicationDto.JobApplicationId);

            if (existingJobApplication == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Job application not found."
                };
            }

            // Preserve immutable fields
            jobApplicationDto.CreatedBy = existingJobApplication.CreatedBy;
            jobApplicationDto.CreatedDate = existingJobApplication.CreatedDate;

            // Update audit fields
            jobApplicationDto.UpdatedBy = jobApplicationDto.UpdatedBy;
            jobApplicationDto.UpdatedDate = DateTime.Now;

            return await _jobApplicationService.UpdateJobApplicationAsync(jobApplicationDto);
        }
        public async Task<ResponseMessage> DeleteJobApplicationAsync(int id)
        {
            var response = await _jobApplicationService.DeleteJobApplicationAsync(id);
            return response;
        }
        public async Task<IEnumerable<JobDetailsForPipeline>> GetJobApplicationByStatusBase(int jobid, string status)
        {
            var itemlist = await _itemList.GetListByListId("HrProcess");
            var statusid = itemlist.Where(li => li.Name == status).Select(li => li.id).FirstOrDefault();
            var jobapplicationlist = await _jobApplicationService.GetJobApplicationByStatus(jobid, statusid);
            List<JobDetailsForPipeline> jobDetailsList = new List<JobDetailsForPipeline>();
            if(jobapplicationlist!=null && jobapplicationlist.Any())
            {
                var mappeddata = from ja in jobapplicationlist
                                 join Item in itemlist
                                 on ja.Status equals Item.id
                                 select new JobApplicationDto
                                 {
                                     JobApplicationId = ja.JobApplicationId,
                                     JobId = ja.JobId,
                                     JobCode = ja.JobCode,
                                     CandidateId = ja.CandidateId,
                                     ResumeScore = ja.ResumeScore,
                                     FinalInterviewScore = ja.FinalInterviewScore,
                                     Status = Item.Name,
                                     AppliedDate = ja.AppliedDate,
                                     CreatedDate = ja.CreatedDate,
                                     UpdatedDate = ja.UpdatedDate,
                                     CreatedBy = ja.CreatedBy,
                                     UpdatedBy = ja.UpdatedBy,
                                 };
                foreach( var item in mappeddata)
                {
                    var candidate = await _candidateService.GetCandiateByIdAsync(item.CandidateId);
                    if (candidate != null)
                    {
                        jobDetailsList.Add(new JobDetailsForPipeline
                        {
                            JobApplicationId = item.JobApplicationId,
                            JobId = item.JobId,
                            JobCode = item.JobCode,
                            CandidateId = item.CandidateId,
                            CandidateName = string.Join(" ", new[] { candidate.FirstName, candidate.MiddleName, candidate.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))),
                            EmailId = candidate.EMAIL_ID,
                            ResumeScore = item.ResumeScore,
                            FinalInterviewScore = item.FinalInterviewScore,
                            Status = item.Status,
                            AppliedDate = item.AppliedDate,
                            CreatedDate = item.CreatedDate,
                            UpdatedDate = item.UpdatedDate,
                            CreatedBy = item.CreatedBy,
                            UpdatedBy = item.UpdatedBy
                        });
                        
                    }
                }
                return jobDetailsList;
            }
            return jobDetailsList;
        }
        public async Task<IEnumerable<JobApplicationDto>> GetJobApplicationByJobIdBase(int? jobId)
        {
            var itemlist = await _itemList.GetListByListId("HrProcess");
            var jobapplicationlist = await _jobApplicationService.GetJobApplicationByJobId(jobId);
            if (jobapplicationlist != null && jobapplicationlist.Any())
            {
                var mappeddata = from ja in jobapplicationlist
                                 join Item in itemlist
                                 on ja.Status equals Item.id
                                 select new JobApplicationDto
                                 {
                                     JobApplicationId = ja.JobApplicationId,
                                     JobId = ja.JobId,
                                     JobCode = ja.JobCode,
                                     CandidateId = ja.CandidateId,
                                     ResumeScore = ja.ResumeScore,
                                     FinalInterviewScore = ja.FinalInterviewScore,
                                     Status = Item.Name,
                                     AppliedDate = ja.AppliedDate,
                                     CreatedDate = ja.CreatedDate,
                                     UpdatedDate = ja.UpdatedDate,
                                     CreatedBy = ja.CreatedBy,
                                     UpdatedBy = ja.UpdatedBy,
                                 };
                return mappeddata;
            }
            return jobapplicationlist;
        }
        public async Task<ResponseMessage> ChangeApplicationStatusBase(int? id, string status,string updatedBy)
        {
            var response = await _jobApplicationService.ChangeApplicationStatus(id, status);
            if (response.IsSuccess && status == "4")
            {
                var jobapplication= await _jobApplicationService.GetJobApplicationByIdAsync(id);
                var interviewConfig = await _interviewConfigurationService.GetInterviewersByjobid(jobapplication.JobId);
                var requestdata = new InterviewScheduleDto
                {
                    CandidateId = jobapplication.CandidateId,
                    JobCode = jobapplication.JobCode,
                    Interviewerid = interviewConfig.Where(x => x.NoOfRounds==1).Select(x=>x.InterviewrId).FirstOrDefault(),
                    InterviewRound = 1,
                    ScheduledDate = null,
                    ScheduleFromTime = null,
                    ScheduleToTime = null,
                    CreatedDate = DateTime.Now,
                    CreatedBy = updatedBy,
                    ScheduledStatus = 0
                };
                var result = await _interviewScheduleService.AddInterviewScheduleAsync(requestdata);
            }
            return response;
        }
        public async Task<JobApplicationProcessSummary> GetJobApplicationSummary(int jobid)
        {
            var jobapplicationlist = await _jobApplicationService.GetJobApplicationByJobId(jobid);

            if (jobapplicationlist == null || !jobapplicationlist.Any())
                return new JobApplicationProcessSummary();

            var statusCount = jobapplicationlist
                .GroupBy(x => x.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            return new JobApplicationProcessSummary
            {
                Stagged = statusCount.GetValueOrDefault("0"),
                Inprogress = statusCount.GetValueOrDefault("1"),
                Shortlist = statusCount.GetValueOrDefault("2"),
                Reject = statusCount.GetValueOrDefault("3"),
                InterviewProcess = statusCount.GetValueOrDefault("4"),
                HrProcess = statusCount.GetValueOrDefault("5"),
                OfferLetterRelease = statusCount.GetValueOrDefault("6"),
                WaitingForApproval = statusCount.GetValueOrDefault("7"),
                Approved = statusCount.GetValueOrDefault("8"),
                OfferLetterSend = statusCount.GetValueOrDefault("9"),
                OfferLetterAccepted = statusCount.GetValueOrDefault("10"),
                OfferRejecetd = statusCount.GetValueOrDefault("11"),
                Joined = statusCount.GetValueOrDefault("12")
            };
        }

        public async Task<IEnumerable<CandidateJobApplication>> GetJobApplicationBaseBYCandidate(string candidateId)
        {
            var applications = (await _jobApplicationService.GetJobApplicationByCandidate(candidateId))?.ToList()
                ?? new List<JobApplicationDto>();

            if (applications.Count == 0)
                return Enumerable.Empty<CandidateJobApplication>();

            var candidate = await _candidateService.GetCandiateByIdAsync(candidateId);

            // These calls remain sequential because ItemListBase uses scoped services that may share a DbContext.
            var processLookup = BuildLookup(await _itemList.GetListByListId("HrProcess"));
            var departmentLookup = BuildLookup(await _itemList.GetDepartmentList());
            var designationLookup = BuildLookup(await _itemList.GetDesignationList());
            var sectionLookup = BuildLookup(await _itemList.GetSectionList());
            var companyLookup = BuildLookup(await _itemList.GetCompanyList());
            var criticalSkillLookup = BuildLookup(await _itemList.GetGenericListByType("CriticalSkill"));
            var softSkillLookup = BuildLookup(await _itemList.GetGenericListByType("SoftSkill"));
            var optionalSkillLookup = BuildLookup(await _itemList.GetGenericListByType("OptionalSkill"));

            // Fetch each referenced job only once, even if duplicate application rows exist.
            var jobsById = new Dictionary<int, JobPostingDto>();
            foreach (var jobId in applications.Where(x => x.JobId.HasValue)
                         .Select(x => x.JobId!.Value)
                         .Distinct())
            {
                var job = await _jobPostingService.GetJobPostingById(jobId);
                if (job != null)
                    jobsById[jobId] = job;
            }

            var candidateName = candidate == null
                ? null
                : string.Join(" ", new[] { candidate.FirstName, candidate.MiddleName, candidate.LastName }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));

            var criticalSkills = MapIdsToNames(candidate?.Crit_Skills, criticalSkillLookup);
            var softSkills = MapIdsToNames(candidate?.Soft_Skills, softSkillLookup);
            var optionalSkills = MapIdsToNames(candidate?.Opt_Skills, optionalSkillLookup);

            return applications.Select(row =>
            {
                JobPostingDto? job = null;
                if (row.JobId.HasValue)
                    jobsById.TryGetValue(row.JobId.Value, out job);

                return new CandidateJobApplication
                {
                    CandidateId = row.CandidateId ?? candidate?.CID ?? candidateId,
                    CandidateName = candidateName,
                    JobTitle = job?.JOB_Title,
                    JobDescription = job?.JOB_Description,
                    JobCode = row.JobCode ?? job?.JOB_CODE,
                    Department = GetLookupValue(job?.Dept_id, departmentLookup),
                    Section = GetLookupValue(job?.Sec_id, sectionLookup),
                    Designation = GetLookupValue(job?.Des_Id, designationLookup),
                    CompanyId = job?.Coid,
                    CompanyName = GetLookupValue(job?.Coid, companyLookup),
                    CriticalSkills = criticalSkills,
                    SoftSkills = softSkills,
                    OptionalSkills = optionalSkills,
                    ApplicationStatus = GetLookupValue(row.Status, processLookup),
                    ResumeScore = row.ResumeScore,
                    FinalInterviewScore = row.FinalInterviewScore
                };
            }).ToList();

            static Dictionary<string, string> BuildLookup(IEnumerable<ItemListResponse>? items)
            {
                return (items ?? Enumerable.Empty<ItemListResponse>())
                    .Where(x => !string.IsNullOrWhiteSpace(x.id))
                    .GroupBy(x => x.id!.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        group => group.Key,
                        group => group.First().Name ?? group.Key,
                        StringComparer.OrdinalIgnoreCase);
            }

            static string? GetLookupValue(string? id, IReadOnlyDictionary<string, string> lookup)
            {
                if (string.IsNullOrWhiteSpace(id))
                    return null;

                var key = id.Trim();
                return lookup.TryGetValue(key, out var name) ? name : key;
            }

            static string? MapIdsToNames(string? ids, IReadOnlyDictionary<string, string> lookup)
            {
                if (string.IsNullOrWhiteSpace(ids))
                    return null;

                return string.Join(", ", ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(id => lookup.TryGetValue(id, out var name) ? name : id));
            }
        }
    }
}
