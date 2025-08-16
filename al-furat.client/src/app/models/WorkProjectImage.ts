import { BaseEntity } from './BaseEntity';
import { Image } from './Image';

export interface WorkProjectImage extends BaseEntity {
  altText?: string;
  caption?: string;
  displayOrder: number;
  workProjectId: number;
  
  // Image relationship
  imageId?: number;
  image?: Image;
} 