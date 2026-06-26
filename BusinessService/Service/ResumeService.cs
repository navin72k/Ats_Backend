using ApplicationGate.AdoConnection;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using ApplicationGate.Configuration;
namespace BusinessService.Service
{
    public class ResumeService: IResumeService
    {
        private readonly ISpExecutor _spExecutor;
        public ResumeService(ISpExecutor spExecutor)
        {
            _spExecutor = spExecutor;
        }
        public async Task<IEnumerable<ResumeUploadDto>> GetAllResume()
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText= Constant.Usp_GetResumeUpload
            };
            var result=await _spExecutor.ExecuteParametrizeCommandAsync(cmd);
            List<ResumeUploadDto> uploadDtos = new List<ResumeUploadDto>();
            if (result != null && result.Rows.Count > 0)
            {
                foreach(DataRow item in result.Rows)
                {
                    uploadDtos.Add(new ResumeUploadDto
                    {
                        Id =item.Field<int?>("ID"),
                        ResumeName=item.Field<string>("ResumeName"),
                        StoragePath=item.Field<string>("StoragePath"),
                        R_Status=item.Field<string>("R_Status"),
                        OriginalFileNAME=item.Field<string>("OriginalFileName")
                    });
                }
                return uploadDtos;
            }
            return uploadDtos;
        }
    }
}
