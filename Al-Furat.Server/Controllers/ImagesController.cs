using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ImagesController(IImageService imageService, ILogger<ImagesController> logger) : ControllerBase
{
    [HttpPost("upload")]
    public async Task<ActionResult<ImageInfoDto>> UploadImage([FromForm] ImageUploadDto uploadDto)
    {
        try
        {
            var result = await imageService.UploadImageAsync(uploadDto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error uploading image");
            return StatusCode(statusCode: 500, "An error occurred while uploading the image");
        }
    }

    [HttpPost("upload-multiple")]
    public async Task<ActionResult<List<ImageInfoDto>>> UploadMultipleImages([FromForm] List<IFormFile> files, [FromForm] string? category, [FromForm] int? entityId, [FromForm] string? entityType)
    {
        try
        {
            var uploadDtos = files.Select(file => new ImageUploadDto
            (
                File: file,
                Category: category,
                EntityId: entityId,
                EntityType: entityType
            )).ToList();

            var results = await imageService.UploadMultipleImagesAsync(uploadDtos);
            return Ok(results);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error uploading multiple images");
            return StatusCode(statusCode: 500, "An error occurred while uploading the images");
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<ImageInfoDto>>> GetAllImages()
    {
        try
        {
            var images = await imageService.GetAllImagesAsync();
            return Ok(images);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all images");
            return StatusCode(statusCode: 500, "An error occurred while retrieving images");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ImageInfoDto>> GetImageById(int id)
    {
        try
        {
            var image = await imageService.GetImageByIdAsync(id);
            if (image is null)
            {
                return NotFound();
            }

            return Ok(image);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving image with ID: {Id}", id);
            return StatusCode(statusCode: 500, "An error occurred while retrieving the image");
        }
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<List<ImageInfoDto>>> GetImagesByCategory(string category)
    {
        try
        {
            var images = await imageService.GetImagesByCategoryAsync(category);
            return Ok(images);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving images by category: {Category}", category);
            return StatusCode(statusCode: 500, "An error occurred while retrieving images");
        }
    }

    [HttpGet("entity/{entityType}/{entityId}")]
    public async Task<ActionResult<List<ImageInfoDto>>> GetImagesByEntity(string entityType, int entityId)
    {
        try
        {
            var images = await imageService.GetImagesByEntityAsync(entityType, entityId);
            return Ok(images);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving images for entity: {EntityType} {EntityId}", entityType, entityId);
            return StatusCode(statusCode: 500, "An error occurred while retrieving images");
        }
    }

    // [HttpGet("file/{*filePath}")]
    // public async Task<IActionResult> GetImageFile(string filePath)
    // {
    //     try
    //     {
    //         var imageBytes = await imageService.GetImageBytesAsync(filePath);
    //         if (imageBytes is null)
    //         {
    //             return NotFound();
    //         }
    //
    //         var contentType = await imageService.GetImageContentTypeAsync(filePath) ?? "application/octet-stream";
    //         return File(imageBytes, contentType);
    //     }
    //     catch (Exception ex)
    //     {
    //         logger.LogError(ex, "Error retrieving image file: {FilePath}", filePath);
    //         return StatusCode(statusCode: 500, "An error occurred while retrieving the image file");
    //     }
    // }

    [HttpPut("{id}/metadata")]
    public async Task<ActionResult<ImageInfoDto>> UpdateImageMetadata(int id, [FromBody] UpdateImageMetadataDto updateDto)
    {
        try
        {
            var result = await imageService.UpdateImageMetadataAsync(id, updateDto.AltText, updateDto.Caption);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating image metadata for ID: {Id}", id);
            return StatusCode(statusCode: 500, "An error occurred while updating the image metadata");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteImage(int id)
    {
        try
        {
            var result = await imageService.DeleteImageAsync(id);
            if (result == false)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting image with ID: {Id}", id);
            return StatusCode(statusCode: 500, "An error occurred while deleting the image");
        }
    }

    [HttpDelete("entity/{entityType}/{entityId}")]
    public async Task<IActionResult> DeleteImagesByEntity(string entityType, int entityId)
    {
        try
        {
            var result = await imageService.DeleteImagesByEntityAsync(entityType, entityId);
            if (result == false)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting images for entity: {EntityType} {EntityId}", entityType, entityId);
            return StatusCode(statusCode: 500, "An error occurred while deleting the images");
        }
    }

    [HttpGet("validate")]
    public async Task<ActionResult<bool>> ValidateImage([FromQuery] IFormFile? file)
    {
        try
        {
            var isValid = await imageService.IsValidImageFileAsync(file);
            return Ok(isValid);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error validating image file");
            return StatusCode(statusCode: 500, "An error occurred while validating the image file");
        }
    }
}
