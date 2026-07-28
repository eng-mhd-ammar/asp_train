public class FileService : IFileService
{
    private readonly IWebHostEnvironment _environment;

    public FileService(
        IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> UploadAsync(
        IFormFile file,
        string folder)
    {

        var uploads =
            Path.Combine(
                _environment.WebRootPath,
                "uploads",
                folder
            );

        if(!Directory.Exists(uploads))
            Directory.CreateDirectory(uploads);

        var extension =
            Path.GetExtension(file.FileName);

        var fileName =
            Guid.NewGuid()
            + extension;

        var filePath =
            Path.Combine(
                uploads,
                fileName
            );

        using var stream =
            new FileStream(
                filePath,
                FileMode.Create
            );

        await file.CopyToAsync(stream);

        return $"/uploads/{folder}/{fileName}";
    }

    public void Delete(string path)
    {
        var filePath =
            Path.Combine(
                _environment.WebRootPath,
                path.TrimStart('/')
            );

        if(File.Exists(filePath))
            File.Delete(filePath);
    }
}