using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.ImageService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagesController(IImageService imageService) : ControllerBase
{
    [HttpPost("upload")]
    public async Task<ActionResult<ImageInfoDto>> Upload([FromForm] ImageUploadDto dto)
    {
        var result = await imageService.UploadImageAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("upload/multiple")]
    public async Task<ActionResult<List<ImageInfoDto>>> UploadMultiple([FromForm] List<ImageUploadDto> dtos)
    {
        var results = await imageService.UploadMultipleImagesAsync(dtos);
        return Ok(results);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ImageInfoDto?>> GetById(int id)
    {
        var image = await imageService.GetImageByIdAsync(id);
        return image is null ? NotFound() : Ok(image);
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<List<ImageInfoDto>>> GetByCategory(string category)
    {
        var images = await imageService.GetImagesByCategoryAsync(category);
        return Ok(images);
    }

    [HttpGet("entity/{entityType}/{entityId:int}")]
    public async Task<ActionResult<List<ImageInfoDto>>> GetByEntity(string entityType, int entityId)
    {
        var images = await imageService.GetImagesByEntityAsync(entityType, entityId);
        return Ok(images);
    }

    [HttpPost("batch")]
    public async Task<ActionResult<List<ImageInfoDto>>> GetByIds([FromBody] List<int>? ids)
    {
        if (ids is null || ids.Count == 0)
        {
            return BadRequest("ids required");
        }
        
        var images = await imageService.GetImagesByIdsAsync(ids);
        return Ok(images);
    }

    
    [HttpGet("all")]
    public async Task<ActionResult<List<ImageInfoDto>>> GetAll()
    {
        var images = await imageService.GetAllImagesAsync();
        return Ok(images);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ImageInfoDto>> UpdateMetadata(int id, [FromBody] UpdateImageMetadataDto dto)
    {
        var updated = await imageService.UpdateImageMetadataAsync(id, dto.AltText, dto.Caption);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await imageService.DeleteImageAsync(id);
        return success ? NoContent() : NotFound();
    }

    [HttpDelete("entity/{entityType}/{entityId:int}")]
    public async Task<IActionResult> DeleteByEntity(string entityType, int entityId)
    {
        await imageService.DeleteImagesByEntityAsync(entityType, entityId);
        return NoContent();
    }
}
