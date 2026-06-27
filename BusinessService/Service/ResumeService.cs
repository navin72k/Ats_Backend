using ApplicationGate.AdoConnection;
using ApplicationGate.Configuration;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System.Data;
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
            cmd.AddParameter("@Keyword", "GETALL");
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
        public async Task<IEnumerable<ResumeUploadDto>> GetPendingResume()
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_GetResumeUpload
            };
            cmd.AddParameter("@Keyword", "Pending");
            var result = await _spExecutor.ExecuteParametrizeCommandAsync(cmd);
            List<ResumeUploadDto> uploadDtos = new List<ResumeUploadDto>();
            if (result != null && result.Rows.Count > 0)
            {
                foreach (DataRow item in result.Rows)
                {
                    uploadDtos.Add(new ResumeUploadDto
                    {
                        Id = item.Field<int?>("ID"),
                        ResumeName = item.Field<string>("ResumeName"),
                        StoragePath = item.Field<string>("StoragePath"),
                        R_Status = item.Field<string>("R_Status"),
                        OriginalFileNAME = item.Field<string>("OriginalFileName")
                    });
                }
                return uploadDtos;
            }
            return uploadDtos;
        }
        public async Task<ResumeUploadDto> GetResumeById(int id)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_GetResumeUpload
            };
            cmd.AddParameter("@Keyword", "Pending");
            var result = await _spExecutor.ExecuteParametrizeCommandAsync(cmd);
            ResumeUploadDto uploadDtos = new ResumeUploadDto();
            if (result != null && result.Rows.Count > 0)
            {
                foreach (DataRow item in result.Rows)
                {
                    uploadDtos.Id = item.Field<int?>("ID");
                    uploadDtos.ResumeName = item.Field<string>("ResumeName");
                    uploadDtos.StoragePath = item.Field<string>("StoragePath");
                    uploadDtos.R_Status = item.Field<string>("R_Status");
                    uploadDtos.OriginalFileNAME = item.Field<string>("OriginalFileName");
                }
                return uploadDtos;
            }
            return uploadDtos;
        }
        public async Task<ResponseMessage> UploadResume(List<ResumeUploadDto> resumeUploads, string empid)
        {
            DataTable dtable = new DataTable();
            dtable.Columns.Add("ID", typeof(int));
            dtable.Columns.Add("ResumeName", typeof(string));
            dtable.Columns.Add("OriginalFileName", typeof(string));
            dtable.Columns.Add("FilePath", typeof(string));
            dtable.Columns.Add("ResumeStatus", typeof(string));
            foreach(var item in resumeUploads)
            {
                dtable.Rows.Add(
                    item.Id,
                    item.ResumeName,
                    item.OriginalFileNAME,
                    item.StoragePath,
                    item.R_Status
                );
            }
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_ResumeUploadCrud
            };
            cmd.AddParameter("@Keyword", "UPLOAD");
            cmd.AddParameter("@UploadedBy", empid);
            cmd.AddParameter("@Resume", dtable);
            cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
            cmd.AddParameter("@IsSucceed", null, ParamDirection.Output, DbType.Boolean);
            await _spExecutor.ExecuteNonQueryAsync(cmd);
            return new ResponseMessage
            {
                IsSuccess=cmd.GetOutputValue<bool>("@IsSucceed"),
                Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
            };
        }
        public async Task<ResponseMessage> UpdateResume(List<ResumeUploadDto> resumeUploads, string empid)
        {
            DataTable dtable = new DataTable();
            dtable.Columns.Add("ID", typeof(int));
            dtable.Columns.Add("ResumeName", typeof(string));
            dtable.Columns.Add("OriginalFileName", typeof(string));
            dtable.Columns.Add("FilePath", typeof(string));
            dtable.Columns.Add("ResumeStatus", typeof(string));
            foreach (var item in resumeUploads)
            {
                dtable.Rows.Add(
                    item.Id,
                    item.ResumeName,
                    item.OriginalFileNAME,
                    item.StoragePath,
                    item.R_Status
                );
            }
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_ResumeUploadCrud
            };
            cmd.AddParameter("@Keyword", "UPDATE");
            cmd.AddParameter("@UploadedBy", empid);
            cmd.AddParameter("@Resume", dtable);
            cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
            cmd.AddParameter("@IsSucceed", null, ParamDirection.Output, DbType.Boolean);
            await _spExecutor.ExecuteNonQueryAsync(cmd);
            return new ResponseMessage
            {
                IsSuccess = cmd.GetOutputValue<bool>("@IsSucceed"),
                Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
            };
        }
        public async Task<ResponseMessage> DeleteResumes(List<ResumeUploadDto> resumeUploads)
        {
            DataTable dtable = new DataTable();
            dtable.Columns.Add("ID", typeof(int));
            dtable.Columns.Add("ResumeName", typeof(string));
            dtable.Columns.Add("OriginalFileName", typeof(string));
            dtable.Columns.Add("FilePath", typeof(string));
            dtable.Columns.Add("ResumeStatus", typeof(string));
            foreach (var item in resumeUploads)
            {
                dtable.Rows.Add(
                    item.Id,
                    item.ResumeName,
                    item.OriginalFileNAME,
                    item.StoragePath,
                    item.R_Status
                );
            }
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_ResumeUploadCrud
            };
            cmd.AddParameter("@Keyword", "DELETE");
            cmd.AddParameter("@Resume", dtable);
            cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
            cmd.AddParameter("@IsSucceed", null, ParamDirection.Output, DbType.Boolean);
            await _spExecutor.ExecuteNonQueryAsync(cmd);
            return new ResponseMessage
            {
                IsSuccess = cmd.GetOutputValue<bool>("@IsSucceed"),
                Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
            };
        }
    }
}
