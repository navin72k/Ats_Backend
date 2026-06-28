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
        public async Task<ResponseMessage> AddCandidateAsync(CandidateDto candidateDto)
        {
            if(candidateDto == null) return new ResponseMessage { Message = "Candidate data is null", IsSuccess = false };
            var candidateEntity = _mapper.Map<Candidate>(candidateDto);
            await _candidateDbContext.candidates.AddAsync(candidateEntity);
            await _candidateDbContext.SaveChangesAsync();
            return new ResponseMessage { Message = "Candidate added successfully", IsSuccess = true };
        }
        public async Task<ResponseMessage> UpdateCandidateAsync(CandidateDto candidateDto)
        {
            if(candidateDto == null) return new ResponseMessage { Message = "Candidate data is null", IsSuccess = false };
            var existingCandidate = await _candidateDbContext.candidates.FirstOrDefaultAsync(c => c.CID == candidateDto.CID);
            if (existingCandidate == null) return new ResponseMessage { Message = "Candidate not found", IsSuccess = false };
            _mapper.Map(candidateDto, existingCandidate);
            _candidateDbContext.candidates.Update(existingCandidate);
            await _candidateDbContext.SaveChangesAsync();
            return new ResponseMessage { Message = "Candidate updated successfully", IsSuccess = true };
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

    }
}
