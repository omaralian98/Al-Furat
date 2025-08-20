import { BaseEntity } from './BaseEntity';

export interface Image extends BaseEntity {
  url: string;
  altText?: string;
  contentType: string;
  caption?: string;
} 
