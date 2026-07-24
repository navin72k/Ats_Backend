using ApplicationGate.Entities;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;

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
            // Execute all independent tasks in parallel
            var jobTask = _jobPostingService.GetActiveJobPostings();
            var deptTask = _itemListService.GetDepartmentList();
            var secTask = _itemListService.GetSectionList();
            var desTask = _itemListService.GetDesignationList();
            var cmpTask = _itemListService.GetCompanyList();
            var critTask = _itemListService.GetGenericListByType("CriticalSkill");
            var softTask = _itemListService.GetGenericListByType("SoftSkill");
            var optTask = _itemListService.GetGenericListByType("OptionalSkill");
            var locTask = _itemListService.GetLocationList();
            var userTask = _itemListService.GetGenericListByType("User");

            await Task.WhenAll(
                jobTask, deptTask, secTask, desTask, cmpTask,
                critTask, softTask, optTask, locTask, userTask);

            var jobdata = await jobTask;
            var deptlist = await deptTask;
            var seclist = await secTask;
            var desclist = await desTask;
            var cmplist = await cmpTask;
            var critsklist = await critTask;
            var softsklist = await softTask;
            var optsklist = await optTask;
            var loclist = await locTask;
            var userlist = await userTask;

            var mappeddata = (from jb in jobdata
                              join dpl in deptlist on jb.Dept_id equals dpl.Item
                              join se in seclist on jb.Sec_id equals se.Item
                              join des in desclist on jb.Des_Id equals des.Item
                              join cmp in cmplist on jb.Coid equals cmp.Item
                              join lo in loclist on jb.Loc_id equals lo.Item
                              select new JobPostingDto
                              {
                                  Id = jb.Id,
                                  JOB_CODE = jb.JOB_CODE,
                                  JOB_Title = jb.JOB_Title,
                                  JOB_Description = jb.JOB_Description,
                                  Dept_id = dpl.ItemDescription,
                                  Sec_id = se.ItemDescription,
                                  Des_Id = des.ItemDescription,
                                  Coid = cmp.ItemDescription,
                                  No_Vacancy = jb.No_Vacancy,
                                  Crit_Skills = jb.Crit_Skills,
                                  Sof_Skills = jb.Sof_Skills,
                                  Opt_Skills = jb.Opt_Skills,
                                  Loc_id = lo.ItemDescription,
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

            // Fetch interviewers for all jobs in parallel
            var interviewTasks = mappeddata.Select(async jb =>
            {
                var interviewConfig = await _interviewConfigurationService.GetInterviewersByjobid(jb.Id);

                if (interviewConfig != null)
                {
                    var interviewerNames = interviewConfig
                        .OrderBy(x => x.NoOfRounds)
                        .Where(x => x.InterviewrId.HasValue)
                        .Join(userlist,
                            ic => ic.InterviewrId.Value.ToString(),
                            u => u.Item,
                            (ic, u) => u.ItemDescription)
                        .ToList();

                   

                    jb.INTERVIEWERID = string.Join(", ", interviewerNames);
                }
                var criticalSkills = string.Join(", ",
                   (jb.Crit_Skills ?? "")
                       .Split(',', StringSplitOptions.RemoveEmptyEntries)
                       .Select(x => x.Trim())
                       .Join(critsklist,
                             id => id,
                             item => item.Item,
                             (id, item) => item.ItemDescription));

                var softSkills = string.Join(", ",
                (jb.Sof_Skills ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Join(softsklist,
                          id => id,
                          item => item.Item,
                          (id, item) => item.ItemDescription));

                var optionalSkills = string.Join(", ",
                (jb.Opt_Skills ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Join(optsklist,
                          id => id,
                          item => item.Item,
                          (id, item) => item.ItemDescription));

                jb.Crit_Skills = criticalSkills;
                jb.Sof_Skills = softSkills;
                jb.Opt_Skills = optionalSkills;
            });

            await Task.WhenAll(interviewTasks);

            return mappeddata;
        }
    }
}
