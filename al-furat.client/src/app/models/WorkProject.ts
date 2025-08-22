import { BaseEntity } from './BaseEntity';
import { Image } from './Image';

export interface WorkProject extends BaseEntity {
  title: string;
  excerpt?: string;
  description?: string;
  technique?: string;
  materials?: string;
  location?: string;
  completionDate?: Date;
  client?: string;
  dimensions?: string;
  durationInDays?: number;
  galleryImages: Image[];
  mainImage?: Image;
  contentBlocks: WorkProjectContentBlock[];
}

export interface WorkProjectContentBlock {
  id: number;
  displayOrder: number;
  blockType: 'Text' | 'Image' | 'Link' | 'VideoLink';
  image?: Image;
  content?: string;
}
