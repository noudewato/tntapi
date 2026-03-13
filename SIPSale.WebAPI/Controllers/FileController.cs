using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Common.Interfaces;
using SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileStorageService _fileService;

    public FileController(IFileStorageService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var result = await _fileService.UploadAsync(file, "uploads");
        return Ok(result);
    }

    [HttpPost("upload-multiple")]
    public async Task<IActionResult> UploadMultiple(List<IFormFile> files)
    {
        var result = await _fileService.UploadMultipleAsync(files, "uploads");
        return Ok(result);
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromQuery] string filePath)
    {
        var deleted = await _fileService.DeleteAsync(filePath);
        return deleted ? Ok("Deleted") : NotFound("File not found");
    }
}