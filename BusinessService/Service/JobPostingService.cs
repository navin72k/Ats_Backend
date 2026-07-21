using ApplicationGate.AdoConnection;
using ApplicationGate.DbContext;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using ApplicationGate.Configuration;
using Microsoft.Data.SqlClient;
namespace BusinessService.Service
{
    public class JobPostingService:IJobPostingService
    {
        private readonly JobPostingDbContext _jobPostingContext;
        private readonly IMapper _mapper;
        private readonly ISpExecutor _spExecutor;
        public JobPostingService(JobPostingDbContext jobPostingContext, IMapper mapper, ISpExecutor spExecutor)
        {
            _jobPostingContext = jobPostingContext;
            _mapper = mapper;
            _spExecutor = spExecutor;
        }

        public async Task<IEnumerable<JobPostingDto>> GetJobPostings()
        {
            var joblist =await _jobPostingContext.jobPostings.ToListAsync();
            var mappedjob= _mapper.Map<IEnumerable<JobPostingDto>>(joblist);
            return mappedjob;
        }

        public async Task<JobPostingDto> GetJobPostingById(int jobId)
        {
            var jobdata = await _jobPostingContext.jobPostings.Where(x => x.Id == jobId).FirstOrDefaultAsync();
            var mappedjob=_mapper.Map<JobPostingDto>(jobdata);
            return mappedjob;
        }
        public async Task<ResponseMessage> PostJob(JobPostingDto jobPostingDto, string userid)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_JOB_POSTING_Crud
            };
            cmd.AddParameter("@Action", "INSERT");
            cmd.AddParameter("@JOB_CODE", jobPostingDto.JOB_CODE);
            cmd.AddParameter("@JOB_Title", jobPostingDto.JOB_Title);
            cmd.AddParameter("@JOB_Description", jobPostingDto.JOB_Description);
            cmd.AddParameter("@Dept_id", jobPostingDto.Dept_id);
            cmd.AddParameter("@Sec_id", jobPostingDto.Sec_id);
            cmd.AddParameter("@Des_Id", jobPostingDto.Des_Id);
            cmd.AddParameter("@Coid", jobPostingDto.Coid);
            cmd.AddParameter("@No_Vacancy", jobPostingDto.No_Vacancy);
            cmd.AddParameter("@Crit_Skills", jobPostingDto.Crit_Skills);
            cmd.AddParameter("@Sof_Skills", jobPostingDto.Sof_Skills);
            cmd.AddParameter("@Opt_Skills", jobPostingDto.Opt_Skills);
            cmd.AddParameter("@Loc_id", jobPostingDto.Loc_id);
            cmd.AddParameter("@StartDate", jobPostingDto.StartDate);
            cmd.AddParameter("@EndDate", jobPostingDto.EndDate);
            cmd.AddParameter("@CTCFROM", jobPostingDto.CTCFROM);
            cmd.AddParameter("@CTCTO", jobPostingDto.CTCTO);
            cmd.AddParameter("@EXP_YEAR", jobPostingDto.EXP_YEAR);
            cmd.AddParameter("@User", userid);
            cmd.AddParameter("@ISACTIVE", jobPostingDto.ISACTIVE);
            cmd.AddParameter("@INTERVIEW_ROUNDS", jobPostingDto.INTERVIEW_ROUNDS);
            cmd.AddParameter("@INTERVIEWERID", jobPostingDto.INTERVIEWERID);
            cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
            cmd.AddParameter("@IsSucceed", null, ParamDirection.Output, DbType.Boolean);
            await _spExecutor.ExecuteNonQueryAsync(cmd);

            return new ResponseMessage
            {
                IsSuccess = cmd.GetOutputValue<bool>("@IsSucceed"),
                Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
            };

        }
        public async Task<ResponseMessage> UpdateJob(JobPostingDto jobPostingDto, string userid)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText=Constant.Usp_JOB_POSTING_Crud
            };
            cmd.AddParameter("@Action", "UPDATE");
            cmd.AddParameter("@ID", jobPostingDto.Id);
            //cmd.AddParameter("@JOB_CODE", jobPostingDto.JOB_CODE);
            cmd.AddParameter("@JOB_Title", jobPostingDto.JOB_Title);
            cmd.AddParameter("@JOB_Description", jobPostingDto.JOB_Description);
            cmd.AddParameter("@Dept_id", jobPostingDto.Dept_id);
            cmd.AddParameter("@Sec_id", jobPostingDto.Sec_id);
            cmd.AddParameter("@Des_Id", jobPostingDto.Des_Id);
            cmd.AddParameter("@Coid", jobPostingDto.Coid);
            cmd.AddParameter("@No_Vacancy", jobPostingDto.No_Vacancy);
            cmd.AddParameter("@Crit_Skills", jobPostingDto.Crit_Skills);
            cmd.AddParameter("@Sof_Skills", jobPostingDto.Sof_Skills);
            cmd.AddParameter("@Opt_Skills", jobPostingDto.Opt_Skills);
            cmd.AddParameter("@Loc_id", jobPostingDto.Loc_id);
            cmd.AddParameter("@StartDate", jobPostingDto.StartDate);
            cmd.AddParameter("@EndDate", jobPostingDto.EndDate);
            cmd.AddParameter("@CTCFROM", jobPostingDto.CTCFROM);
            cmd.AddParameter("@CTCTO", jobPostingDto.CTCTO);
            cmd.AddParameter("@EXP_YEAR", jobPostingDto.EXP_YEAR);
            cmd.AddParameter("@User", userid);
            cmd.AddParameter("@ISACTIVE", jobPostingDto.ISACTIVE);
            cmd.AddParameter("@INTERVIEW_ROUNDS", jobPostingDto.INTERVIEW_ROUNDS);
            cmd.AddParameter("@INTERVIEWERID", jobPostingDto.INTERVIEWERID);
            cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
            cmd.AddParameter("@IsSucceed", null, ParamDirection.Output, DbType.Boolean);
            await _spExecutor.ExecuteNonQueryAsync(cmd);

            return new ResponseMessage
            {
                IsSuccess = cmd.GetOutputValue<bool>("@IsSucceed"),
                Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
            };
        }
        public async Task<ResponseMessage> DeleteJob(int jobId)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText=Constant.Usp_JOB_POSTING_Crud
            };
            cmd.AddParameter("@ID", jobId);
            cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
            cmd.AddParameter("@IsSucceed",null,ParamDirection.Output, DbType.Boolean);
            await _spExecutor.ExecuteNonQueryAsync(cmd);

            return new ResponseMessage
            {
                IsSuccess = cmd.GetOutputValue<bool>("@IsSucceed"),
                Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
            };
        }
        public async Task<IEnumerable<JobPostingDto>> GetActiveJobPostings()
        {
            var jobData = await _jobPostingContext.jobPostings.Where(x => x.EndDate.HasValue &&
                    x.EndDate.Value.Date >= DateTime.Today &&
                    x.STATUS == "A").ToListAsync();
            var mappedjob = _mapper.Map<IEnumerable<JobPostingDto>>(jobData);
            return mappedjob;
        }
    }
}
