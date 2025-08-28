import { Component, OnInit } from '@angular/core';
import { BlogPostService } from '../../../services/blog-post.service';
import { BlogPost } from '../../../models/BlogPost';

@Component({
  selector: 'app-dashboard-blog',
  templateUrl: './dashboard-blog.component.html',
  styleUrls: ['./dashboard-blog.component.css', '../dashboard.component.css'],
  standalone: false
})
export class DashboardBlogComponent implements OnInit {
  blogPosts: BlogPost[] = [];
  isLoading = true;
  showAddForm = false;
  editingPost: BlogPost | null = null;

  newPost: Partial<BlogPost> = {
    title: '',
    content: '',
    excerpt: '',
    author: '',
    publishDate: new Date(),
    readTimeInMinutes: 5
  };

  constructor(private blogPostService: BlogPostService) {}

  ngOnInit(): void {
    this.loadBlogPosts();
  }

  loadBlogPosts(): void {
    this.isLoading = true;
    this.blogPostService.getBlogPosts().subscribe({
      next: (posts) => {
        this.blogPosts = posts;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading blog posts:', error);
        this.isLoading = false;
      }
    });
  }

  showAddPostForm(): void {
    this.showAddForm = true;
    this.editingPost = null;
    this.resetForm();
  }

  showEditPostForm(post: BlogPost): void {
    this.editingPost = { ...post };
    this.newPost = { ...post };
    this.showAddForm = true;
  }

  cancelForm(): void {
    this.showAddForm = false;
    this.editingPost = null;
    this.resetForm();
  }

  savePost(): void {
    if (this.editingPost) {
      this.updatePost();
    } else {
      this.createPost();
    }
  }

  createPost(): void {
    const post = this.newPost as BlogPost;
    this.blogPostService.createBlogPost(post).subscribe({
      next: (createdPost) => {
        this.blogPosts.push(createdPost);
        this.showAddForm = false;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error creating blog post:', error);
      }
    });
  }

  updatePost(): void {
    if (!this.editingPost) return;

    const post = { ...this.editingPost, ...this.newPost };
    this.blogPostService.updateBlogPost(post).subscribe({
      next: (updatedPost) => {
        const index = this.blogPosts.findIndex(p => p.id === updatedPost.id);
        if (index !== -1) {
          this.blogPosts[index] = updatedPost;
        }
        this.showAddForm = false;
        this.editingPost = null;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error updating blog post:', error);
      }
    });
  }

  deletePost(postId: number): void {
    if (confirm('Are you sure you want to delete this blog post?')) {
      this.blogPostService.deleteBlogPost(postId).subscribe({
        next: () => {
          this.blogPosts = this.blogPosts.filter(p => p.id !== postId);
        },
        error: (error) => {
          console.error('Error deleting blog post:', error);
        }
      });
    }
  }

  private resetForm(): void {
    this.newPost = {
      title: '',
      content: '',
      excerpt: '',
      author: '',
      publishDate: new Date(),
      readTimeInMinutes: 5
    };
  }
}
