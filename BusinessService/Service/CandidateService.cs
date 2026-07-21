using ApplicationGate.DbContext;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
using ApplicationGate.Configuration;
using ApplicationGate.AdoConnection;
using Microsoft.Data.SqlClient;
using System.Data;
namespace BusinessService.Service
{
    public class CandidateService: ICandidateService
    {
        private readonly CandidateDbContext _candidateDbContext;
        private readonly IMapper _mapper;
        private readonly ISpExecutor _spExecutor;
        public CandidateService(CandidateDbContext candidateDbContext, IMapper mapper, ISpExecutor spExecutor)
        {
            _candidateDbContext = candidateDbContext;
            _mapper = mapper;
            _spExecutor= spExecutor;
        }
        public async Task<IEnumerable<CandidateDto>> GetAllCandidateAsync()
        {
            var Candidatedata=await _candidateDbContext.candidates.ToListAsync();
            var mappedCandidates= _mapper.Map<IEnumerable<CandidateDto>>(Candidatedata);
            return mappedCandidates;
        }
        public async Task<CandidateDto> GetCandiateByIdAsync(string id)
        {
            var candidateData =await _candidateDbContext.candidates.FirstOrDefaultAsync(c => c.CID == id);
            return _mapper.Map<CandidateDto>(candidateData);
        }
        public async Task<ResponseMessage> AddCandidateAsync(CandidateDto candidateDto, string userid)
        {
            if (candidateDto == null)
                return new ResponseMessage { Message = "Candidate data is null", IsSuccess = false };

            try
            {
                var candidateEntity = _mapper.Map<Candidate>(candidateDto);
                candidateEntity.CID = await GenerateCandidateIdAsync();
                candidateEntity.CREATED_DATE = DateTime.Now;
                candidateEntity.CREATED_BY = userid;

                await _candidateDbContext.candidates.AddAsync(candidateEntity);
                await _candidateDbContext.SaveChangesAsync();

                return new ResponseMessage { Message = "Candidate added successfully", IsSuccess = true };
            }
            catch (Exception ex)
            {
                return new ResponseMessage { Message = ex.Message, IsSuccess = false }; // was true — bug
            }
        }

        private async Task<string> GenerateCandidateIdAsync()
        {
            const string prefix = "CID";

            var lastCid = await _candidateDbContext.candidates
                .Where(c => c.CID != null && c.CID.StartsWith(prefix))
                .OrderByDescending(c => c.ID)
                .Select(c => c.CID)
                .FirstOrDefaultAsync();

            int nextNumber = 1; // default start -> CID001

            if (!string.IsNullOrEmpty(lastCid))
            {
                var numericPart = lastCid.Substring(prefix.Length); // e.g. "001" from "CID001"
                if (int.TryParse(numericPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"{prefix}{nextNumber:D3}"; // CID001, CID002, ... CID010, CID100, etc.
        }
        public async Task<ResponseMessage> UpdateCandidateAsync(CandidateDto candidateDto, string userid)
        {
            if (candidateDto == null)
                return new ResponseMessage { Message = "Candidate data is null", IsSuccess = false };

            if (string.IsNullOrWhiteSpace(candidateDto.CID))
                return new ResponseMessage { Message = "CID is required", IsSuccess = false };

            if (string.IsNullOrWhiteSpace(userid))
                return new ResponseMessage { Message = "User id is required", IsSuccess = false };

            try
            {
                var existingCandidate = await _candidateDbContext.candidates
                    .FirstOrDefaultAsync(c => c.CID == candidateDto.CID);

                if (existingCandidate == null)
                    return new ResponseMessage { Message = "Candidate not found", IsSuccess = false };

                _mapper.Map(candidateDto, existingCandidate);
                existingCandidate.MODIFIED_DATE = DateTime.Now;
                existingCandidate.MODIFIED_BY = userid;

                // no need to call Update() — existingCandidate is already tracked
                // by the context since it was fetched via FirstOrDefaultAsync
                await _candidateDbContext.SaveChangesAsync();

                return new ResponseMessage { Message = "Candidate updated successfully", IsSuccess = true };
            }
            catch (Exception ex)
            {
                return new ResponseMessage { Message = ex.Message, IsSuccess = false };
            }
        }
        public async Task<ResponseMessage> DeleteCandidateAsync(string id)
        {
            var existingCandidate = await _candidateDbContext.candidates.FirstOrDefaultAsync(c => c.CID == id);
            if (existingCandidate == null) return new ResponseMessage { Message = "Candidate not found", IsSuccess = false };
            _candidateDbContext.candidates.Remove(existingCandidate);
            await _candidateDbContext.SaveChangesAsync();
            return new ResponseMessage { Message = "Candidate deleted successfully", IsSuccess = true };
        }
        public async Task<ResponseMessage> RegisterNewCandidate(CandidateRegistrationDto candidateRegistration)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_CandidateRegistration
            };
            cmd.AddParameter("@CandidateId", candidateRegistration.CandidateId);
            cmd.AddParameter("@FullName", candidateRegistration.FullName);
            cmd.AddParameter("@Email", candidateRegistration.Email);
            cmd.AddParameter("@PhoneNo", candidateRegistration.PhoneNo);
            cmd.AddParameter("@Password", candidateRegistration.Password);
            cmd.AddParameter("@Action", "INSERT");
            cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
            cmd.AddParameter("@IsSucceed", null, ParamDirection.Output, DbType.Boolean);
            await _spExecutor.ExecuteNonQueryAsync(cmd);
            return new ResponseMessage
            {
                IsSuccess = cmd.GetOutputValue<bool>("@IsSucceed"),
                Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
            };

        }

        public async Task<UserCredentials> GetCandidateCredentialsAsync(string emailid)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_GetCandidateCred
            };
            cmd.AddParameter("@KeyWord", "LogCred");
            cmd.AddParameter("@EmailId", emailid);
            var result=await _spExecutor.ExecuteParametrizeCommandAsync(cmd);
            UserCredentials credentials = new UserCredentials();
            if (result!=null && result.Rows.Count > 0)
            {
                var row = result.Rows[0];

                return new UserCredentials
                {
                    // 2. Map the columns safely handles DBNull
                    EmailId = row["EmailId"] != DBNull.Value ? row["EmailId"].ToString() : null,
                    Password = row["Password"] != DBNull.Value ? row["Password"].ToString() : null,
                    IsActive = row["IsActive"] != DBNull.Value ? Convert.ToBoolean(row["IsActive"]) : null,
                    UserRole = row["CRole"]!=DBNull.Value?Convert.ToInt32(row["CRole"].ToString()) :null
                };
            }
            return credentials;
        }

        public async Task<CandidateRegistrationDto> GetCandidateRegistrationAsync(string emailid)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_GetCandidateCred
            };
            cmd.AddParameter("@KeyWord", "GetById");
            cmd.AddParameter("@EmailId", emailid);
            var result = await _spExecutor.ExecuteParametrizeCommandAsync(cmd);
            if (result != null && result.Rows.Count > 0)
            {
                var row= result.Rows[0];
                return new CandidateRegistrationDto
                {
                    CandidateId = row["CandidateId"] != DBNull.Value ? Convert.ToInt32(row["CandidateId"].ToString()) : null,
                    FullName = row["FullName"]!=DBNull.Value? row["FullName"].ToString():null,
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString():null,
                    PhoneNo = row["PhoneNo"] != DBNull.Value ? row["PhoneNo"].ToString():null,
                    Password = row["Password"]!=DBNull.Value? row["Password"].ToString():null,
                    IsActive = row["IsActive"]!=DBNull.Value?Convert.ToBoolean(row["IsActive"].ToString()):null,
                    CRole = row["CRole"]!=DBNull.Value? Convert.ToInt32(row["CRole"].ToString()):null
                };
            }
            return new CandidateRegistrationDto();
        }

        public async Task<IEnumerable<CandidateDto>> GetUnassignedCandidateAsync(int? jobid)
        {
            var Candidatedata = await _candidateDbContext.candidates.Where(x=>x.JOB_ID==0 || x.JOB_ID== jobid).ToListAsync();
            var mappedCandidates = _mapper.Map<IEnumerable<CandidateDto>>(Candidatedata);
            return mappedCandidates;
        }
        public async Task<IEnumerable<CandidateDto>> GetCandidateByJobIdAsync(int? JobId)
        {
            var Candidatedata = await _candidateDbContext.candidates.Where(x => x.JOB_ID == JobId).ToListAsync();
            var mappedCandidates = _mapper.Map<IEnumerable<CandidateDto>>(Candidatedata);
            return mappedCandidates;
        }
    }
}
