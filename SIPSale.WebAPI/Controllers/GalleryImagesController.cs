using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.GalleryImages;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GalleryImagesController : BaseController
{
    public GalleryImagesController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAllGalleryImages()
    {
        try
        {
            var galleryImages = await _unitOfWork.GalleryImages.GetAll();
            if (galleryImages == null || !galleryImages.Any())
                return NotFound("No gallery images found");
            
            // Map the gallery images to DTOs
            var galleryImagesWithDetails = galleryImages.Select(image => new GalleryImagesResponse()
            {
                Id = image.Id,
                Title = image.Title,
                Category = image.Category,
                UploadedAt = image.UploadedAt,
                UpdatedBy = image.UpdatedBy,
                ImageUrl = image.ImageUrl,
                Description = image.Description,
                UpdatedByName = _unitOfWork.Users.GetById(image.UpdatedBy.Value)?.Result.FullName
            });
            return Ok(galleryImagesWithDetails);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetGalleryImageById(int id)
    {
        try
        {
            var galleryImage = await _unitOfWork.GalleryImages.GetById(id);
            if (galleryImage == null)
                return NotFound("Gallery image not found");

            return Ok(galleryImage);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpPost("")]
    public async Task<IActionResult> CreateGalleryImage([FromBody] GalleryImagesDto galleryImageRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var galleryImage = _mapper.Map<Domain.Entities.GalleryImage>(galleryImageRequest);
            await _unitOfWork.GalleryImages.Add(galleryImage);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetGalleryImageById), new { id = galleryImage.Id }, galleryImage);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGalleryImage(int id, [FromBody] GalleryImagesDto updateGalleryImageRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var existingGalleryImage = await _unitOfWork.GalleryImages.GetById(id);
            if (existingGalleryImage == null)
                return NotFound("Gallery image not found");

            _mapper.Map(updateGalleryImageRequest, existingGalleryImage);
            
            existingGalleryImage.UpdatedBy = updateGalleryImageRequest.UpdatedBy;
            await _unitOfWork.CompleteAsync();
            return Ok(existingGalleryImage);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGalleryImage(int id)
    {
        try
        {
            var galleryImage = await _unitOfWork.GalleryImages.GetById(id);
            if (galleryImage == null)
                return NotFound("Gallery image not found");

            await _unitOfWork.GalleryImages.Delete(galleryImage);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
}