# Al-Furat Admin Dashboard

This is the admin dashboard for the Al-Furat website, allowing administrators to manage content including Work Projects, Gallery Items, Blog Posts, and Team Members.

## Features

### Authentication
- **Login Page**: Secure login for administrators
- **Demo Credentials**: 
  - Username: `admin`
  - Password: `admin123`
- **Session Management**: Automatic login persistence using localStorage
- **Route Protection**: Dashboard routes are protected with authentication guard

### Dashboard Overview
- **Statistics Cards**: Shows count of Work Projects, Gallery Items, Blog Posts, and Team Members
- **Quick Actions**: Direct links to add new content
- **Responsive Design**: Works on desktop and mobile devices

### Content Management

#### Work Projects
- **View All Projects**: Grid layout with project cards
- **Add New Project**: Form with fields for title, description, image URL, project URL, technologies, and active status
- **Edit Projects**: Inline editing with pre-filled forms
- **Delete Projects**: Confirmation dialog before deletion
- **Status Management**: Active/Inactive toggle

#### Gallery Management
- **View All Items**: Grid layout with gallery item cards
- **Add New Item**: Form with fields for title, description, image URL, and active status
- **Edit Items**: Inline editing with pre-filled forms
- **Delete Items**: Confirmation dialog before deletion
- **Status Management**: Active/Inactive toggle

#### Blog Management
- **View All Posts**: Grid layout with blog post cards
- **Add New Post**: Form with fields for title, content, image URL, and active status
- **Edit Posts**: Inline editing with pre-filled forms
- **Delete Posts**: Confirmation dialog before deletion
- **Content Preview**: Shows excerpt of blog content
- **Status Management**: Active/Inactive toggle

#### Team Members
- **View All Members**: Grid layout with team member cards
- **Add New Member**: Form with fields for name, position, bio, image URL, and active status
- **Edit Members**: Inline editing with pre-filled forms
- **Delete Members**: Confirmation dialog before deletion
- **Status Management**: Active/Inactive toggle

## Technical Details

### Architecture
- **Angular 19**: Modern Angular framework
- **TypeScript**: Type-safe development
- **Responsive Design**: Mobile-first approach
- **Component-Based**: Modular architecture

### Services
- **AuthService**: Handles authentication and session management
- **WorkProjectService**: Manages work projects CRUD operations
- **GalleryService**: Manages gallery items CRUD operations
- **BlogPostService**: Manages blog posts CRUD operations
- **TeamMemberService**: Manages team members CRUD operations

### Security
- **Route Guards**: Protects dashboard routes from unauthorized access
- **Session Persistence**: Uses localStorage for session management
- **Form Validation**: Client-side validation for all forms

### UI/UX Features
- **Modern Design**: Clean, professional interface
- **Loading States**: Spinner animations during data loading
- **Empty States**: Helpful messages when no data exists
- **Hover Effects**: Interactive elements with smooth transitions
- **Form Modals**: Overlay forms for better UX
- **Status Indicators**: Visual indicators for active/inactive items

## Getting Started

1. **Access the Dashboard**: Navigate to `/login` in your browser
2. **Login**: Use the demo credentials (admin/admin123)
3. **Navigate**: Use the sidebar to access different sections
4. **Manage Content**: Add, edit, or delete content as needed

## File Structure

```
src/app/
├── pages/
│   ├── login/                    # Login page
│   └── dashboard/                # Dashboard pages
│       ├── dashboard.component.ts # Main dashboard
│       ├── work-projects/        # Work projects management
│       ├── gallery/              # Gallery management
│       ├── blog/                 # Blog management
│       └── team/                 # Team members management
├── layouts/
│   └── dashboard-layout/         # Dashboard layout with sidebar
├── services/
│   ├── auth.service.ts           # Authentication service
│   ├── work-project.service.ts   # Work projects API service
│   ├── gallery.service.ts        # Gallery API service
│   ├── blog-post.service.ts      # Blog posts API service
│   └── team-member.service.ts    # Team members API service
├── guards/
│   └── auth.guard.ts             # Route protection guard
└── models/                       # TypeScript interfaces
```

## API Integration

The dashboard integrates with the existing .NET backend API endpoints:

- `GET /api/WorkProjects` - Get all work projects
- `POST /api/WorkProjects` - Create new work project
- `PUT /api/WorkProjects/{id}` - Update work project
- `DELETE /api/WorkProjects/{id}` - Delete work project

- `GET /api/Gallery` - Get all gallery items
- `POST /api/Gallery` - Create new gallery item
- `PUT /api/Gallery/{id}` - Update gallery item
- `DELETE /api/Gallery/{id}` - Delete gallery item

- `GET /api/BlogPosts` - Get all blog posts
- `POST /api/BlogPosts` - Create new blog post
- `PUT /api/BlogPosts/{id}` - Update blog post
- `DELETE /api/BlogPosts/{id}` - Delete blog post

- `GET /api/TeamMembers` - Get all team members
- `POST /api/TeamMembers` - Create new team member
- `PUT /api/TeamMembers/{id}` - Update team member
- `DELETE /api/TeamMembers/{id}` - Delete team member

## Future Enhancements

- **Real Authentication**: Replace mock authentication with JWT tokens
- **Image Upload**: Add file upload functionality for images
- **Rich Text Editor**: Add WYSIWYG editor for blog content
- **Bulk Operations**: Add bulk delete/edit functionality
- **Search & Filter**: Add search and filtering capabilities
- **Pagination**: Add pagination for large datasets
- **Export/Import**: Add data export and import functionality
- **Audit Log**: Add activity logging for admin actions

