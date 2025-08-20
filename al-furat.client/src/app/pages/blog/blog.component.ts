import { Component, OnInit } from '@angular/core';
import { BlogPost } from '../../models/BlogPost';

@Component({
  selector: 'app-blog',
  standalone: false,
  templateUrl: './blog.component.html',
  styleUrl: './blog.component.css'
})
export class BlogComponent implements OnInit {
  blogPosts: BlogPost[] = [];
  featuredPosts: BlogPost[] = [];

  ngOnInit(): void {
    this.loadBlogPosts();
    this.loadFeaturedPosts();
  }

  private loadBlogPosts(): void {
  }

  private loadFeaturedPosts(): void {
    //this.featuredPosts = this.blogPosts.filter(post => post.isFeatured);
  }

  formatDate(date: Date): string {
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  getFeaturedImageUrl(post: BlogPost): string {
    return post.featuredImage?.url || '../../../assets/images/blog/default-blog-image.jpg';
  }

  getFeaturedImageAlt(post: BlogPost): string {
    return post.featuredImage?.altText || post.title;
  }
}
