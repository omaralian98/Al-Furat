import {BaseEntity} from './BaseEntity';
import {Image, UploadImage} from './Image';
import {LanguageCode} from './LanguageCode';

export interface BlogPost extends BaseEntity {
  title: string;
  excerpt?: string;
  content?: string;
  author: string;
  publishDate: Date;
  readTimeInMinutes: number;
  featuredImage?: Image;
  translations?: BlogPostTranslation[];
}

export interface CreateBlogPost {
  author?: string;
  publishDate?: Date;
  readTimeInMinutes?: number;
  featuredImage?: UploadImage;
  translations?: BlogPostTranslation[];
}

export interface UpdateBlogPost {
  id: number;
  author?: string;
  publishDate?: Date;
  readTimeInMinutes?: number;
  featuredImage?: Image;
  featuredImageToReplace?: UploadImage;
  translations?: BlogPostTranslation[];
}

export interface BlogPostTranslation {
  languageCode: LanguageCode;
  title: string;
  excerpt?: string;
  content?: string;
}
