# Al-Furat Frontend Client

This is the Angular frontend application for the Al-Furat project, designed to work with the .NET backend API.

## 🚀 Features

- **Multi-language Support**: English and Arabic with RTL support
- **Lazy Loading**: Efficient data loading with pagination and caching
- **API Integration**: Full integration with backend REST APIs
- **Responsive Design**: Mobile-first responsive components
- **Image Management**: Centralized image handling with the backend

## 🏗️ Architecture

### Models
All models extend `BaseEntity` and include:
- **BaseEntity**: Common properties (id, createdAt, updatedAt, isDeleted, isActive)
- **Image**: Image management with metadata and relationships
- **LocalizedContent**: Multi-language content support
- **Entity Models**: TeamMember, WorkProject, BlogPost, Service, GalleryItem

### Services

#### Core Services
- **ApiService**: Base HTTP service with error handling and retry logic
- **LanguageService**: Language switching and RTL support
- **LocalizationService**: Localized content management
- **DataLoadingService**: Lazy loading and pagination utilities

#### Entity Services
- **TeamMemberService**: Team member operations
- **WorkProjectService**: Work project operations
- **BlogPostService**: Blog post operations
- **ServiceService**: Service operations
- **GalleryService**: Gallery operations

### Data Loading Patterns

#### Lazy Loading
```typescript
// Create lazy loading data source
const lazyDataSource = this.dataLoadingService.createLazyDataSource<TeamMember>(
  (params) => this.teamMemberService.getAll({ isActive: true }, params),
  {
    pageSize: 6,
    autoLoad: true,
    cacheResults: true,
    resetOnRefresh: true
  }
);

// Subscribe to data changes
lazyDataSource.data$.subscribe(state => {
  this.dataState = state;
});

// Load more data
lazyDataSource.loadMore();

// Refresh data
lazyDataSource.refresh();
```

#### Pagination
```typescript
// Create paginated data source
const paginatedDataSource = this.dataLoadingService.createPaginatedDataSource<WorkProject>(
  (params) => this.workProjectService.getAll({}, params),
  { pageSize: 12, autoLoad: true }
);

// Navigate pages
paginatedDataSource.nextPage();
paginatedDataSource.previousPage();
paginatedDataSource.goToPage(2);
```

#### Search
```typescript
// Create search data source
const searchDataSource = this.dataLoadingService.createSearchDataSource<BlogPost>(
  (term) => this.blogPostService.search(term)
);

// Perform search
searchDataSource.search('design trends');
```

### Localization

#### Using LocalizationService
```typescript
// Get localized content
const localized = this.localizationService.getLocalizedContent(
  teamMember,
  teamMember.name,
  teamMember.bio
);

// Get localized title
const title = this.localizationService.getLocalizedTitle(teamMember, teamMember.name);

// Get localized description
const description = this.localizationService.getLocalizedDescription(teamMember, teamMember.bio);

// Check if localized content exists
const hasLocalized = this.localizationService.hasLocalizedContent(teamMember);
```

#### Using Entity Services
```typescript
// Get localized title from service
const title = this.teamMemberService.getLocalizedTitle(teamMember, 'en');

// Get localized description from service
const description = this.teamMemberService.getLocalizedDescription(teamMember, 'en');
```

## 📱 Components

### TeamMembersListComponent
Example component demonstrating:
- Lazy loading with pagination
- Localized content display
- Image handling
- Error states and loading indicators

```typescript
@Component({
  selector: 'app-team-members-list',
  template: `...`,
  styles: [`...`]
})
export class TeamMembersListComponent implements OnInit, OnDestroy {
  dataState: DataState<TeamMember> = { /* ... */ };
  
  ngOnInit(): void {
    this.initializeLazyLoading();
  }
  
  private initializeLazyLoading(): void {
    this.lazyDataSource = this.dataLoadingService.createLazyDataSource<TeamMember>(
      (params) => this.teamMemberService.getAll({ isActive: true }, params),
      { pageSize: 6, autoLoad: true, cacheResults: true }
    );
  }
}
```

## 🔧 Configuration

### API Endpoints
The application is configured to proxy API calls to `/api/*` which should be configured to point to your backend server.

### Language Support
- **English (en)**: Default language, LTR direction
- **Arabic (ar)**: RTL direction support

### Environment Variables
Configure your environment files for different API endpoints:

```typescript
// environment.ts
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api'
};

// environment.prod.ts
export const environment = {
  production: true,
  apiUrl: 'https://your-api-domain.com/api'
};
```

## 🚀 Getting Started

### Prerequisites
- Node.js (v18 or higher)
- Angular CLI (v19 or higher)
- Backend API running

### Installation
```bash
# Install dependencies
npm install

# Start development server
npm start

# Build for production
npm run build
```

### Development
```bash
# Generate new component
ng generate component components/my-component

# Generate new service
ng generate service services/my-service

# Generate new model
ng generate interface models/MyModel
```

## 📚 Usage Examples

### Fetching Team Members
```typescript
// Get all active team members
this.teamMemberService.getActive().subscribe(members => {
  this.teamMembers = members;
});

// Get team member by ID
this.teamMemberService.getById(1).subscribe(member => {
  this.selectedMember = member;
});

// Search team members
this.teamMemberService.search('designer').subscribe(results => {
  this.searchResults = results;
});
```

### Working with Images
```typescript
// Access image URL
const imageUrl = teamMember.profileImage?.url;

// Access image metadata
const altText = teamMember.profileImage?.altText;
const caption = teamMember.profileImage?.caption;

// Check if image exists
if (teamMember.profileImage) {
  // Image is available
}
```

### Language Switching
```typescript
// Switch to Arabic
this.localizationService.switchLanguage('ar');

// Get current language
const currentLang = this.localizationService.getCurrentLanguage();

// Get language direction
const direction = this.localizationService.getCurrentLanguageDirection();
```

## 🔒 Security

- All API calls include proper error handling
- Input validation on all forms
- XSS protection through Angular's built-in sanitization
- CORS configuration handled by backend

## 📊 Performance

- **Lazy Loading**: Data loaded on-demand with pagination
- **Caching**: API responses cached for 5 minutes
- **Image Optimization**: Images served through optimized backend endpoints
- **Bundle Splitting**: Angular automatic code splitting

## 🧪 Testing

```bash
# Run unit tests
npm test

# Run e2e tests
npm run e2e

# Generate test coverage
npm run test:coverage
```

## 🚀 Deployment

### Build
```bash
npm run build
```

### Production Considerations
- Enable production mode
- Configure CDN for images
- Set up proper caching headers
- Monitor API performance

## 📝 API Documentation

The frontend integrates with the following backend endpoints:

- **Team Members**: `/api/TeamMembers`
- **Work Projects**: `/api/WorkProjects`
- **Blog Posts**: `/api/BlogPosts`
- **Services**: `/api/Services`
- **Gallery**: `/api/Gallery`
- **Images**: `/api/Images`

For detailed API documentation, see the backend Swagger documentation at `/swagger`.

## 🤝 Contributing

1. Follow Angular style guide
2. Use TypeScript strict mode
3. Implement proper error handling
4. Add unit tests for new features
5. Update documentation

## 📄 License

This project is proprietary software. All rights reserved.
