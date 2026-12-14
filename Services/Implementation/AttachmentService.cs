using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Services.Implementation
{
    public class AttachmentService : IAttachmentService
    {
      
        private const long MaxSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedEx={".png","jpg","jpeg"};

        public IWebHostEnvironment Env { get; }
      public AttachmentService(IWebHostEnvironment env)
            {
              Env = env;
            }
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct)
        {
           
            //check stream
            if (fileStream is null || !fileStream.CanRead) return null;
            if(fileStream.Length ==0||fileStream.Length>MaxSize) return null;
            //check file Extention
            var Extention = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extention) || !AllowedEx.Contains(Extention)) return null;

            var UploadFolderPath = GetFolderPath(folderName);
            //Alter
            Directory.CreateDirectory(UploadFolderPath);

            //MAkeFile Uniqe
            var StoredFileName = $"{Guid.NewGuid()}{Extention}";
            //Build Full path
            var fileFullPath = Path.Combine(UploadFolderPath, StoredFileName);
            
           

                try
                {
                     using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                //CopyFileStram
                     await fileStream.CopyToAsync(fs, ct);
                //return file name
                return StoredFileName;
                  }
                catch(Exception ex)
                {
                Console.WriteLine(ex);
                return null;
                  }
        }
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(Env.ContentRootPath, folderName);
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;
            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }
            catch(Exception ex)
             {
                Console.WriteLine(ex);
                return false;
            }
        }

        public (Stream stream, string ContentType)? GetFile(string fileName, string folderName)
        {

            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;
            var ContentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return (stream, ContentType);
        }
    }
}
