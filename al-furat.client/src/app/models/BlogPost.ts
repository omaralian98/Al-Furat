import { BaseEntity } from './BaseEntity';
import { Image } from './Image';
import { LocalizedContent } from './LocalizedContent';

export interface BlogPost extends BaseEntity {
  title: string;
  excerpt?: string;
  content?: string;
  author: string;
  publishDate: Date;
  category: string;
  tags?: string;
  readTime: number;
  isFeatured: boolean;
  displayOrder: number;
  slug?: string;
  
  // Navigation properties
  localizedContents: LocalizedContent[];
  
  // Image relationship
  featuredImageId?: number;
  featuredImage?: Image;
}

export interface BlogCategory {
  id: string;
  name: string;
  description: string;
  postCount: number;
}
