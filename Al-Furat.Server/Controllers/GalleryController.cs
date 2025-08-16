using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GalleryController(IGalleryService galleryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<GalleryItem>>> GetGalleryItems()
    {
        var items = await galleryService.GetAllAsync();
        return Ok(items);
    }
    

    [HttpGet("{id}")]
    public async Task<ActionResult<GalleryItem>> GetGalleryItem(int id)
    {
        var item = await galleryService.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }
    
    
    [HttpPost]
    public async Task<ActionResult<GalleryItem>> CreateGalleryItem(GalleryItem item)
    {
        var createdItem = await galleryService.CreateAsync(item);
        return CreatedAtAction(nameof(GetGalleryItem), new { id = createdItem.Id }, createdItem);
    }

    [HttpPost("{id}/sub-items")]
    public async Task<ActionResult<GalleryItem>> AddSubItem(int id, GalleryItem subItem)
    {
        try
        {
            var item = await galleryService.AddSubItemAsync(id, subItem);
            return Ok(item);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGalleryItem(int id, GalleryItem item)
    {
        if (id != item.Id)
        {
            return BadRequest();
        }

        var updatedItem = await galleryService.UpdateAsync(item);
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

    [HttpDelete("{id}/sub-items/{subItemId}")]
    public async Task<IActionResult> RemoveSubItem(int id, int subItemId)
    {
        var result = await galleryService.RemoveSubItemAsync(id, subItemId);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id}/localized-content")]
    public async Task<ActionResult<GalleryItem>> AddGalleryItemTranslation(int id, GalleryItemTranslation content)
    {
        try
        {
            var item = await galleryService.AddGalleryItemTranslationAsync(id, content);
            return Ok(item);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}/localized-content/{contentId}")]
    public async Task<IActionResult> RemoveGalleryItemTranslation(int id, int contentId)
    {
        var result = await galleryService.RemoveGalleryItemTranslationAsync(id, contentId);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
