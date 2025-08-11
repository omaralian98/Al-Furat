import { Component, OnInit } from '@angular/core';
import { BlogPost, BlogCategory } from '../../models/BlogPost';

@Component({
  selector: 'app-blog',
  standalone: false,
  templateUrl: './blog.component.html',
  styleUrl: './blog.component.css'
})
export class BlogComponent implements OnInit {
  blogPosts: BlogPost[] = [];
  categories: BlogCategory[] = [];
  featuredPosts: BlogPost[] = [];
  selectedCategory: string = 'all';

  ngOnInit(): void {
    this.loadCategories();
    this.loadBlogPosts();
    this.loadFeaturedPosts();
  }

  private loadCategories(): void {
    this.categories = [
      {
        id: 'all',
        name: 'All Posts',
        description: 'All blog posts',
        postCount: 12
      },
      {
        id: 'craftsmanship',
        name: 'Craftsmanship',
        description: 'Stories about traditional Eastern crafts and techniques',
        postCount: 5
      },
      {
        id: 'heritage',
        name: 'Heritage',
        description: 'Exploring the rich cultural heritage of the East',
        postCount: 4
      },
      {
        id: 'tutorials',
        name: 'Tutorials',
        description: 'Learn about mosaic and inlay techniques',
        postCount: 3
      }
    ];
  }

  private loadBlogPosts(): void {
    this.blogPosts = [
      {
        id: '1',
        title: 'The Art of Damascus Mosaic: A Timeless Tradition',
        excerpt: 'Discover the intricate world of Damascus mosaic art, where each piece tells a story of cultural heritage and masterful craftsmanship.',
        content: 'Full article content here...',
        author: 'Samir Al-Alyan',
        publishDate: new Date('2024-12-15'),
        category: 'craftsmanship',
        tags: ['mosaic', 'damascus', 'tradition'],
        imageUrl: '../../../assets/images/blog/damascus-mosaic.jpg',
        readTime: 8,
        featured: true
      },
      {
        id: '2',
        title: 'Mother-of-Pearl Inlay: The Jewel of Eastern Furniture',
        excerpt: 'Learn about the delicate art of mother-of-pearl inlay that has adorned Eastern furniture for centuries.',
        content: 'Full article content here...',
        author: 'Ahmad Hassan',
        publishDate: new Date('2024-12-10'),
        category: 'craftsmanship',
        tags: ['inlay', 'mother-of-pearl', 'furniture'],
        imageUrl: '../../../assets/images/blog/mother-of-pearl.jpg',
        readTime: 6
      },
      {
        id: '3',
        title: 'Preserving Cultural Heritage Through Craftsmanship',
        excerpt: 'How traditional Eastern crafts serve as guardians of cultural identity and historical memory.',
        content: 'Full article content here...',
        author: 'Layla Mansour',
        publishDate: new Date('2024-12-05'),
        category: 'heritage',
        tags: ['heritage', 'culture', 'preservation'],
        imageUrl: '../../../assets/images/blog/cultural-heritage.jpg',
        readTime: 10,
        featured: true
      },
      {
        id: '4',
        title: 'Step-by-Step: Creating Your First Mosaic Pattern',
        excerpt: 'A beginner-friendly guide to creating beautiful mosaic patterns using traditional techniques.',
        content: 'Full article content here...',
        author: 'Fatima Al-Zahra',
        publishDate: new Date('2024-11-28'),
        category: 'tutorials',
        tags: ['tutorial', 'mosaic', 'beginner'],
        imageUrl: '../../../assets/images/blog/mosaic-tutorial.jpg',
        readTime: 12
      },
      {
        id: '5',
        title: 'The Symbolism Behind Eastern Geometric Patterns',
        excerpt: 'Explore the deep spiritual and cultural meanings embedded in traditional Eastern geometric designs.',
        content: 'Full article content here...',
        author: 'Omar Khalil',
        publishDate: new Date('2024-11-20'),
        category: 'heritage',
        tags: ['patterns', 'symbolism', 'geometry'],
        imageUrl: '../../../assets/images/blog/geometric-patterns.jpg',
        readTime: 7
      },
      {
        id: '6',
        title: 'From Workshop to Masterpiece: The Al-Furat Process',
        excerpt: 'Take a behind-the-scenes look at how our artisans transform raw materials into works of art.',
        content: 'Full article content here...',
        author: 'Saeed Al-Alyan',
        publishDate: new Date('2024-11-15'),
        category: 'craftsmanship',
        tags: ['process', 'workshop', 'artisans'],
        imageUrl: '../../../assets/images/blog/workshop-process.jpg',
        readTime: 9,
        featured: true
      }
    ];
  }

  private loadFeaturedPosts(): void {
    this.featuredPosts = this.blogPosts.filter(post => post.featured);
  }

  filterByCategory(categoryId: string): void {
    this.selectedCategory = categoryId;
  }

  get filteredPosts(): BlogPost[] {
    if (this.selectedCategory === 'all') {
      return this.blogPosts;
    }
    return this.blogPosts.filter(post => post.category === this.selectedCategory);
  }

  formatDate(date: Date): string {
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }
}
