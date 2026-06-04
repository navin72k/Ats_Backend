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
namespace BusinessService.Service
{
    public class CandidateService: ICandidateService
    {
        public readonly ICandidateService _candidateService;
        public readonly CandidateDbContext _candidateDbContext;
        public readonly IMapper _mapper;
        public CandidateService(ICandidateService candidateService, CandidateDbContext candidateDbContext, IMapper mapper)
        {
            _candidateService = candidateService;
            _candidateDbContext = candidateDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<CandidateDto>> GetAllCandidateAsync()
        {
            var Candidatedata=await _candidateDbContext.candidates.ToListAsync();
            var mappedCandidates= _mapper.Map<IEnumerable<CandidateDto>>(Candidatedata);
            return mappedCandidates;
        }
        public async Task<CandidateDto> GetCandiateByIdAsync(string id)
        {
            var candidateData =await _candidateDbContext.candidates.FirstOrDefaultAsync(c => c.CandidateId == id);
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
            var existingCandidate = await _candidateDbContext.candidates.FirstOrDefaultAsync(c => c.CandidateId == candidateDto.CandidateId);
            if (existingCandidate == null) return new ResponseMessage { Message = "Candidate not found", IsSuccess = false };
            _mapper.Map(candidateDto, existingCandidate);
            _candidateDbContext.candidates.Update(existingCandidate);
            await _candidateDbContext.SaveChangesAsync();
            return new ResponseMessage { Message = "Candidate updated successfully", IsSuccess = true };
        }
        public async Task<ResponseMessage> DeleteCandidateAsync(string id)
        {
            var existingCandidate = await _candidateDbContext.candidates.FirstOrDefaultAsync(c => c.CandidateId == id);
            if (existingCandidate == null) return new ResponseMessage { Message = "Candidate not found", IsSuccess = false };
            _candidateDbContext.candidates.Remove(existingCandidate);
            await _candidateDbContext.SaveChangesAsync();
            return new ResponseMessage { Message = "Candidate deleted successfully", IsSuccess = true };
        }
    }
}
