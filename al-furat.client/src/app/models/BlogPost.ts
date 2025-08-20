import { BaseEntity } from './BaseEntity';
import { Image } from './Image';

export interface BlogPost extends BaseEntity {
  title: string;
  excerpt?: string;
  content?: string;
  author: string;
  publishDate: Date;
  readTimeInMinutes: number;
  featuredImage?: Image;
}
