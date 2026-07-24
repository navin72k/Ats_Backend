using ApplicationGate.Entities;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace BaseApplication.JobPosting
{
    public class JobPostingBase
    {
        private readonly IJobPostingService _jobPostingService;
        private readonly IInterviewConfigurationService _interviewConfigurationService;
        private readonly IitemListService _itemListService;
        public JobPostingBase(IJobPostingService jobPostingService, IInterviewConfigurationService interviewConfigurationService, IitemListService iitemListService)
        {
            _jobPostingService = jobPostingService;
            _interviewConfigurationService = interviewConfigurationService;
            _itemListService = iitemListService;
        }
        public async Task<IEnumerable<JobPostingDto>> GetJobPostingsBase()
        {
            var jobdata = await _jobPostingService.GetJobPostings();
            var mappeddata = jobdata.Select(jp =>
            {
                jp.STATUS = jp.STATUS switch
                {
                    "A" => "Approved",
                    "R" => "Rejected",
                    _ => "Pending"
                };
                return jp;
            });
            return mappeddata;
        }
        public async Task<JobPostingDto> GetJobPostingByIdBase(int jobId)
        {
            var jobposting = await _jobPostingService.GetJobPostingById(jobId);
            if (jobposting == null)
            {
                return new JobPostingDto();
            }
            var interviewConfig = await _interviewConfigurationService.GetInterviewersByjobid(jobId);
            if(interviewConfig != null)
            {
                var interwerids = interviewConfig.OrderBy(inc => inc.NoOfRounds).Select(inc => inc.InterviewrId).ToList();
                jobposting.INTERVIEWERID=string.Join(",", interwerids);
            }

            
            return jobposting;
        }
        public async Task<ResponseMessage> PostJobBase(JobPostingDto jobPostingDto, string userid)
        {
            var result = await _jobPostingService.PostJob(jobPostingDto, userid);
            return result;
        }
        public async Task<ResponseMessage> UpdateJobBase(JobPostingDto jobPostingDto, string userid)
        {
            var result = await _jobPostingService.UpdateJob(jobPostingDto, userid);
            return result;
        }
        public async Task<ResponseMessage> DeleteJobBase(int jobId)
        {
            var result = await _jobPostingService.DeleteJob(jobId);
            return result;
        }

        public async Task<IEnumerable<JobPostingDto>> GetActiveJobs()
        {
            // Load primary job list first. Underlying service must use AsNoTracking() for read-only queries to improve perf.
            var jobdata = (await _jobPostingService.GetActiveJobPostings())?.ToList() ?? new List<JobPostingDto>();
            if (!jobdata.Any())
                return Enumerable.Empty<JobPostingDto>();

            // Load lookup lists sequentially (safe with scoped DbContext). These are typically small tables.
            var deptlist = (await _itemListService.GetDepartmentList())?.ToList() ?? new List<ItemListTableDto>();
            var seclist = (await _itemListService.GetSectionList())?.ToList() ?? new List<ItemListTableDto>();
            var desclist = (await _itemListService.GetDesignationList())?.ToList() ?? new List<ItemListTableDto>();
            var cmplist = (await _itemListService.GetCompanyList())?.ToList() ?? new List<ItemListTableDto>();
            var loclist = (await _itemListService.GetLocationList())?.ToList() ?? new List<ItemListTableDto>();
            var critsklist = (await _itemListService.GetGenericListByType("CriticalSkill"))?.ToList() ?? new List<ItemListTableDto>();
            var softsklist = (await _itemListService.GetGenericListByType("SoftSkill"))?.ToList() ?? new List<ItemListTableDto>();
            var optsklist = (await _itemListService.GetGenericListByType("OptionalSkill"))?.ToList() ?? new List<ItemListTableDto>();
            var userlist = (await _itemListService.GetGenericListByType("User"))?.ToList() ?? new List<ItemListTableDto>();

            // Create dictionaries for O(1) lookups
            var deptDict = deptlist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);
            var secDict = seclist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);
            var desDict = desclist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);
            var compDict = cmplist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);
            var locDict = loclist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);
            var critDict = critsklist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);
            var softDict = softsklist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);
            var optDict = optsklist.ToDictionary(x => x.Item?.ToString() ?? string.Empty, x => x.ItemDescription);

            // Keep original job map to access raw skill id strings later
            var originalById = jobdata.ToDictionary(j => j.Id);

            // Project jobs into DTOs using lookups
            var mappeddata = jobdata.Select(jb => new JobPostingDto
            {
                Id = jb.Id,
                JOB_CODE = jb.JOB_CODE,
                JOB_Title = jb.JOB_Title,
                JOB_Description = jb.JOB_Description,
                Dept_id = deptDict.GetValueOrDefault(jb.Dept_id?.ToString() ?? string.Empty),
                Sec_id = secDict.GetValueOrDefault(jb.Sec_id?.ToString() ?? string.Empty),
                Des_Id = desDict.GetValueOrDefault(jb.Des_Id?.ToString() ?? string.Empty),
                Coid = compDict.GetValueOrDefault(jb.Coid?.ToString() ?? string.Empty),
                No_Vacancy = jb.No_Vacancy,
                Crit_Skills = jb.Crit_Skills,
                Sof_Skills = jb.Sof_Skills,
                Opt_Skills = jb.Opt_Skills,
                Loc_id = locDict.GetValueOrDefault(jb.Loc_id?.ToString() ?? string.Empty),
                StartDate = jb.StartDate,
                EndDate = jb.EndDate,
                STATUS = jb.STATUS switch
                {
                    "A" => "Approved",
                    "R" => "Rejected",
                    _ => "Pending"
                },
                CTCFROM = jb.CTCFROM,
                CTCTO = jb.CTCTO,
                EXP_YEAR = jb.EXP_YEAR,
                APPROVEDBY = jb.APPROVEDBY,
                ISACTIVE = jb.ISACTIVE,
                INTERVIEW_ROUNDS = jb.INTERVIEW_ROUNDS,
                INTERVIEWERID = string.Empty,
            }).ToList();

            // Fetch interviewers and convert skill ids to names sequentially to avoid concurrent DbContext access.
            foreach (var jb in mappeddata)
            {
                // Interviewers
                var interviewConfig = await _interviewConfigurationService.GetInterviewersByjobid(jb.Id);
                if (interviewConfig != null)
                {
                    var interwerids = interviewConfig.OrderBy(inc => inc.NoOfRounds)
                                        .Where(inc => inc.InterviewrId.HasValue)
                                        .Select(inc => inc.InterviewrId.Value.ToString())
                                        .ToList();
                    jb.INTERVIEWERID = string.Join(",", interwerids);
                }

                // Skills: use original raw strings
                if (originalById.TryGetValue(jb.Id, out var original))
                {
                    string JoinDescriptions(string raw, Dictionary<string, string> dict)
                    {
                        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
                        return string.Join(", ", raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim())
                            .Select(key => dict.GetValueOrDefault(key) ?? string.Empty)
                            .Where(v => !string.IsNullOrEmpty(v)));
                    }

                    jb.Crit_Skills = JoinDescriptions(original.Crit_Skills ?? string.Empty, critDict);
                    jb.Sof_Skills = JoinDescriptions(original.Sof_Skills ?? string.Empty, softDict);
                    jb.Opt_Skills = JoinDescriptions(original.Opt_Skills ?? string.Empty, optDict);
                }
            }

            return mappeddata;
        }
    }
}
