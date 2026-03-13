using Microsoft.AspNetCore.Http;
using SIPSale.Application.Common.Interfaces;
using SIPSale.Application.Common.Models;
using Microsoft.Extensions.Hosting;


namespace SIPSale.Insfrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IHostEnvironment _env;

    public FileStorageService(IHostEnvironment env)
    {
        _env = env;
    }

    public async Task<UploadResult> UploadAsync(IFormFile file, string folder)
    {
        var uploads = Path.Combine(_env.ContentRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), folder);
        if (!Directory.Exists(uploads))
            Directory.CreateDirectory(uploads);

        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(uploads, fileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        return new UploadResult
        {
            FileName = fileName,
            FilePath = $"/{folder}/{fileName}",
            Message = "Upload successful"
        };
    }

    public async Task<List<UploadResult>> UploadMultipleAsync(List<IFormFile> files, string folder)
    {
        var results = new List<UploadResult>();
        foreach (var file in files)
        {
            var result = await UploadAsync(file, folder);
            results.Add(result);
        }
        return results;
    }

    public Task<bool> DeleteAsync(string filePath)
    {
        var fullPath = Path.Combine(_env.ContentRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), filePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }
}