using BusinessModelLayer.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
namespace BaseApplication.FileStorage
{
    public class FileService: IFileService
    {
        private readonly string _baseDirectory;
        public FileService(IConfiguration configuration)
        {
            _baseDirectory = configuration["FileStorage:BasePath"]
                ?? Path.Combine(Directory.GetCurrentDirectory(), "Storage");
        }
        public async Task<FileUploadResponse> WriteFileAsync(IFormFile file, string folder)
        {
            var folderpath=Path.Combine(_baseDirectory, folder);
            if(!Directory.Exists(folderpath))
                Directory.CreateDirectory(folderpath);
            // 1. Separate the raw file name and the extension
            var rawFileName = Path.GetFileNameWithoutExtension(file.FileName);
            var extension = Path.GetExtension(file.FileName); // e.g., ".pdf" or ".docx"

            // 2. Put the GUID *before* the extension
            var fileName = $"{rawFileName}_{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(folderpath, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return new FileUploadResponse
            {
                FileName = fileName,
                FilePath = fullPath
            };
        }
        public async Task<byte[]> ReadFileAsync(string folder, string fileName)
        {
            var fullPath = GetFilePath(folder, fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"File not found: {fileName}");

            return await File.ReadAllBytesAsync(fullPath);
        }
        public bool DeleteFile(string folder, string fileName)
        {
            var fullPath = GetFilePath(folder, fileName);

            if (!File.Exists(fullPath)) return false;

            File.Delete(fullPath);
            return true;
        }
        public string GetFilePath(string folder, string fileName)
            => Path.Combine(_baseDirectory, folder, fileName);

    }
}
