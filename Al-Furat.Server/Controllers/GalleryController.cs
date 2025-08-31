using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.GalleryItems;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GalleryController(IGalleryService galleryService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<GalleryItemDto>>> GetGalleryItems(
        [FromQuery] QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default)
    {
        var items = await galleryService.GetAllAsync(queryParametersDto, cancellationToken);
        return Ok(items);
    }
    
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<GalleryItemDto>> GetGalleryItem(int id,
        CancellationToken cancellationToken = default)
    {
        var item = await galleryService.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<GalleryItemDto>> CreateGalleryItem(
        [FromForm] CreateGalleryItemDto createGalleryItemDto,
        CancellationToken cancellationToken = default)
    {
        var createdItem = await galleryService.CreateAsync(createGalleryItemDto, cancellationToken);
        return CreatedAtAction(nameof(GetGalleryItem), new { id = createdItem.Id }, createdItem);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateGalleryItem([FromForm] UploadGalleryItemDto uploadGalleryItemDto,
        CancellationToken cancellationToken = default)
    {
        var updatedItem = await galleryService.UpdateAsync(uploadGalleryItemDto, cancellationToken);
        return Ok(updatedItem);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGalleryItem(int id, CancellationToken cancellationToken = default)
    {
        var result = await galleryService.DeleteAsync(id, cancellationToken);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }

    
    [AllowAnonymous]
    [HttpGet("config")]
    public async Task<IActionResult> GetGalleryConfiguration(CancellationToken cancellationToken = default)
    {
        var config = await galleryService.GetGalleryConfigurationAsync(cancellationToken);

        if (config is null)
        {
            return NotFound();
        }

        return Ok(config);
    }


    [HttpPut("config")]
    public async Task<ActionResult<GalleryConfigurationDto>> SetGalleryConfiguration(
        GalleryConfigurationDto galleryConfigurationDto, CancellationToken cancellationToken = default)
    {
        var config = await galleryService.SetGalleryConfigurationAsync(galleryConfigurationDto, cancellationToken);

        return Ok(config);
    }
}