# Al-Furat Backend API

This is the backend API for the Al-Furat project, built with ASP.NET Core 8 and Entity Framework Core with PostgreSQL.

## Features

- **Multi-language Support**: Full localization support for Arabic and English content
- **RESTful API**: Complete CRUD operations for all entities
- **PostgreSQL Database**: Robust and scalable database solution
- **Entity Framework Core**: Modern ORM with code-first approach
- **Swagger Documentation**: Interactive API documentation
- **CORS Support**: Cross-origin resource sharing enabled

## Project Structure

```
Al-Furat.Server/
├── Controllers/          # API Controllers
├── Data/                 # Database context and initializer
├── Interfaces/           # Service interfaces
├── Models/               # Entity models
├── Services/             # Service implementations
└── Program.cs            # Application entry point
```

## Models

### Core Entities
- **TeamMember**: Team members with roles and social links
- **WorkProject**: Portfolio projects with categories and techniques
- **BlogPost**: Blog posts with categories and tags
- **GalleryItem**: Gallery items with hierarchical structure
- **Service**: Services offered by the company
- **LocalizedContent**: Multi-language content support

### Base Entity
All models inherit from `BaseEntity` which provides:
- Auto-incrementing ID
- Created/Updated timestamps
- Soft delete support
- Active/Inactive status

## API Endpoints

### Team Members
- `GET /api/TeamMembers` - Get all team members
- `GET /api/TeamMembers/active` - Get active team members
- `GET /api/TeamMembers/{id}` - Get team member by ID
- `GET /api/TeamMembers/by-role/{role}` - Get members by role
- `GET /api/TeamMembers/by-email/{email}` - Get member by email
- `POST /api/TeamMembers` - Create new team member
- `PUT /api/TeamMembers/{id}` - Update team member
- `DELETE /api/TeamMembers/{id}` - Delete team member
- `POST /api/TeamMembers/{id}/localized-content` - Add localized content
- `DELETE /api/TeamMembers/{id}/localized-content/{contentId}` - Remove localized content

### Work Projects
- `GET /api/WorkProjects` - Get all projects
- `GET /api/WorkProjects/featured` - Get featured projects
- `GET /api/WorkProjects/by-category/{category}` - Get projects by category
- `GET /api/WorkProjects/by-technique/{technique}` - Get projects by technique
- `GET /api/WorkProjects/{id}` - Get project by ID
- `POST /api/WorkProjects` - Create new project
- `PUT /api/WorkProjects/{id}` - Update project
- `DELETE /api/WorkProjects/{id}` - Delete project
- `POST /api/WorkProjects/{id}/gallery-images` - Add gallery image
- `DELETE /api/WorkProjects/{id}/gallery-images/{imageId}` - Remove gallery image
- `POST /api/WorkProjects/{id}/localized-content` - Add localized content
- `DELETE /api/WorkProjects/{id}/localized-content/{contentId}` - Remove localized content

### Blog Posts
- `GET /api/BlogPosts` - Get all blog posts
- `GET /api/BlogPosts/featured` - Get featured posts
- `GET /api/BlogPosts/by-category/{category}` - Get posts by category
- `GET /api/BlogPosts/by-author/{author}` - Get posts by author
- `GET /api/BlogPosts/by-tag/{tag}` - Get posts by tag
- `GET /api/BlogPosts/by-slug/{slug}` - Get post by slug
- `GET /api/BlogPosts/{id}` - Get post by ID
- `POST /api/BlogPosts` - Create new post
- `PUT /api/BlogPosts/{id}` - Update post
- `DELETE /api/BlogPosts/{id}` - Delete post
- `POST /api/BlogPosts/{id}/localized-content` - Add localized content
- `DELETE /api/BlogPosts/{id}/localized-content/{contentId}` - Remove localized content

### Gallery
- `GET /api/Gallery` - Get all gallery items
- `GET /api/Gallery/root` - Get root gallery items
- `GET /api/Gallery/{id}` - Get gallery item by ID
- `GET /api/Gallery/{id}/sub-items` - Get sub-items
- `POST /api/Gallery` - Create new gallery item
- `POST /api/Gallery/{id}/sub-items` - Add sub-item
- `PUT /api/Gallery/{id}` - Update gallery item
- `DELETE /api/Gallery/{id}` - Delete gallery item
- `DELETE /api/Gallery/{id}/sub-items/{subItemId}` - Remove sub-item
- `POST /api/Gallery/{id}/localized-content` - Add localized content
- `DELETE /api/Gallery/{id}/localized-content/{contentId}` - Remove localized content

### Services
- `GET /api/Services` - Get all services
- `GET /api/Services/featured` - Get featured services
- `GET /api/Services/by-slug/{slug}` - Get service by slug
- `GET /api/Services/{id}` - Get service by ID
- `POST /api/Services` - Create new service
- `PUT /api/Services/{id}` - Update service
- `DELETE /api/Services/{id}` - Delete service
- `POST /api/Services/{id}/localized-content` - Add localized content
- `DELETE /api/Services/{id}/localized-content/{contentId}` - Remove localized content

## Localization Support

The API supports multiple languages through the `LocalizedContent` entity. Each content item can have multiple language versions with:

- **Title**: Localized title
- **Description**: Localized description
- **Content**: Full localized content
- **Meta Information**: SEO-friendly meta tags

### Supported Languages
- English (en)
- Arabic (ar)

## Database Setup

### Prerequisites
- PostgreSQL 12 or higher
- .NET 8 SDK

### Connection String
Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=al_furat_db;Username=your_username;Password=your_password;Port=5432"
  }
}
```

### Database Creation
The database will be automatically created when you run the application for the first time. Sample data will be seeded automatically.

## Running the Application

1. **Update Connection String**: Modify `appsettings.json` with your PostgreSQL credentials
2. **Restore Dependencies**: `dotnet restore`
3. **Build Project**: `dotnet build`
4. **Run Application**: `dotnet run`

The application will:
- Create the database if it doesn't exist
- Apply all Entity Framework configurations
- Seed the database with sample data
- Start the API server

## API Documentation

Once the application is running, you can access the Swagger documentation at:
- **Swagger UI**: `https://localhost:5001/swagger`
- **API Endpoints**: `https://localhost:5001/api/`

## Sample Data

The application comes with pre-seeded data including:
- Sample team members
- Example work projects
- Sample blog posts
- Basic services
- Gallery items
- Localized content in English and Arabic

## Development

### Adding New Models
1. Create the model class in the `Models` folder
2. Inherit from `BaseEntity` if appropriate
3. Add to `ApplicationDbContext`
4. Configure in `OnModelCreating` method
5. Create corresponding service interface and implementation
6. Add controller with CRUD operations

### Adding New Languages
1. Create new `LocalizedContent` entries with the new language code
2. Update the frontend to support the new language
3. Consider adding language validation in the API

## Security Considerations

- Update the connection string with secure credentials
- Consider implementing authentication for admin operations
- Review CORS policy for production deployment
- Implement rate limiting for production use

## Production Deployment

1. **Environment Variables**: Use environment variables for sensitive configuration
2. **Database**: Ensure PostgreSQL is properly secured
3. **HTTPS**: Enable HTTPS in production
4. **Logging**: Configure appropriate logging levels
5. **Monitoring**: Add health checks and monitoring

## Support

For questions or issues, please refer to the project documentation or contact the development team. 
 
 
 