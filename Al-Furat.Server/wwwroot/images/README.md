# Image Storage Directory

This directory contains all uploaded images organized by category:

## Directory Structure

- **team/** - Team member profile pictures
- **projects/** - Work project images and galleries
- **blog/** - Blog post featured images
- **gallery/** - General gallery images
- **services/** - Service-related images
- **uploads/** - General uploads and temporary images

## File Naming Convention

Images are automatically renamed using the following format:
`{originalName}_{timestamp}_{randomGuid}.{extension}`

Example: `profile_20241211_143022_a1b2c3d4.jpg`

## Access URLs

Images can be accessed via:
- **Direct file access**: `/images/{category}/{filename}`
- **API endpoint**: `/api/Images/file/{filePath}`
- **Database record**: `/api/Images/{id}`

## Security

- Only image files (jpg, jpeg, png, gif, webp) are allowed
- Maximum file size: 10MB
- Files are validated for content type and extension
- Soft delete is implemented (files are marked as deleted but not physically removed immediately) 
 
 
 