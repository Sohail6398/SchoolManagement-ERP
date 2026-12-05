using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public class FileUploadService:IFileUploadService
    {
        private readonly IWebHostEnvironment _env;

        public FileUploadService(IWebHostEnvironment env)
        {
            this._env = env;
        }

        public async Task<string> UploadAsync(IFormFile file, string folderName, Guid? schoolId = null)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Invalid file");

            // Root path (wwwroot)
            var rootPath = _env.WebRootPath;

            // uploads/schools/{schoolId}/folderName
            var relativeFolder = schoolId.HasValue
                ? Path.Combine(CommonProperties.Upload, CommonProperties.ScchoolFolder, schoolId.Value.ToString(), folderName)
                : Path.Combine(CommonProperties.AdministrationFolder, folderName);

            var fullFolderPath = Path.Combine(rootPath, relativeFolder);

            // Create directory if not exists
            if (!Directory.Exists(fullFolderPath))
                Directory.CreateDirectory(fullFolderPath);

            // Generate unique file name
            var extension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid():N}{extension}";

            var fullFilePath = Path.Combine(fullFolderPath, uniqueFileName);

            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine(relativeFolder, uniqueFileName)
            .Replace("\\", "/");
        }
    }
}
