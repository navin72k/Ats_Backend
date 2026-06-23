using BusinessModelLayer.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaseApplication.FileStorage
{
    public interface IFileService
    {
        Task<FileUploadResponse> WriteFileAsync(IFormFile file, string folder);
        Task<byte[]> ReadFileAsync(string folder, string fileName);
        bool DeleteFile(string folder, string fileName);
        string GetFilePath(string folder, string fileName);
    }
}
