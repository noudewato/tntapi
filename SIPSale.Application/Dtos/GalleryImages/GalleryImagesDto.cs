namespace SIPSale.Application.Dtos.GalleryImages;

public class GalleryImagesDto
{
    public int Id { get; set; }

    public string ImageUrl { get; set; } = null!;

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }

    public DateTime? UploadedAt { get; set; }

    public int? UpdatedBy { get; set; }
}