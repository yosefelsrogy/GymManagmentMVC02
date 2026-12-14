namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream fileStream,string fileName,string folderName, CancellationToken ct);
        bool Delete(string fileName,string folderName);
        (Stream stream,string ContentType)? GetFile(string fileName,string folderName);
    }
}
