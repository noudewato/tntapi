using Microsoft.AspNetCore.Http;
using SIPSale.Application.Common.Models;

namespace SIPSale.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<UploadResult> UploadAsync(IFormFile file, string folder);
    Task<List<UploadResult>> UploadMultipleAsync(List<IFormFile> files, string folder);
    Task<bool> DeleteAsync(string filePath);
}