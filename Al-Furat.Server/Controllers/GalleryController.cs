using Al_Furat.Server.Dtos.GalleryItems;
using Al_Furat.Server.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GalleryController(IGalleryService galleryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<GalleryItemDto>>> GetGalleryItems()
    {
        var items = await galleryService.GetAllAsync();
        return Ok(items);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<GalleryItemDto>> GetGalleryItem(int id)
    {
        var item = await galleryService.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<GalleryItemDto>> CreateGalleryItem(CreateGalleryItemDto createGalleryItemDto)
    {
        var createdItem = await galleryService.CreateAsync(createGalleryItemDto);
        return CreatedAtAction(nameof(GetGalleryItem), new { id = createdItem.Id }, createdItem);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateGalleryItem(UploadGalleryItemDto uploadGalleryItemDto)
    {
        var updatedItem = await galleryService.UpdateAsync(uploadGalleryItemDto);
        return Ok(updatedItem);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGalleryItem(int id)
    {
        var result = await galleryService.DeleteAsync(id);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }


    [HttpGet("config")]
    public async Task<IActionResult> GetGalleryConfiguration()
    {
        await Task.Delay(3000);

        var config = await galleryService.GetGalleryConfiguration();

        if (config is null)
        {
            return NotFound();
        }

        return Ok(config);
    }    
    

    [HttpPut("config")]
    public async Task<ActionResult<GalleryConfigurationDto>> SetGalleryConfiguration(
        GalleryConfigurationDto galleryConfigurationDto)
    {
        var config = await galleryService.SetGalleryConfiguration(galleryConfigurationDto);

        return Ok(config);
    }
}