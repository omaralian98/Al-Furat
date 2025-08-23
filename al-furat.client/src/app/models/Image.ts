import { BaseEntity } from './BaseEntity';

export interface Image extends BaseEntity {
  url: string;
  altText?: string;
  contentType: string;
  caption?: string;
} 

export interface UploadImage {
  file: File;
  altText?: string;
  caption?: string;
} 
