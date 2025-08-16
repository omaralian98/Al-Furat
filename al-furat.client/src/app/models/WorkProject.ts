import { BaseEntity } from './BaseEntity';
import { Image } from './Image';
import { LocalizedContent } from './LocalizedContent';
import { WorkProjectImage } from './WorkProjectImage';

export interface WorkProject extends BaseEntity {
  title: string;
  description?: string;
  category: string;
  technique?: string;
  materials?: string;
  completionDate?: Date;
  client?: string;
  location?: string;
  dimensions?: string;
  duration?: string;
  isFeatured: boolean;
  displayOrder: number;
  
  // Navigation properties
  galleryImages: WorkProjectImage[];
  localizedContents: LocalizedContent[];
  
  // Image relationship
  mainImageId?: number;
  mainImage?: Image;
}

export interface WorkCategory {
  id: string;
  name: string;
  description: string;
  projectCount: number;
}
