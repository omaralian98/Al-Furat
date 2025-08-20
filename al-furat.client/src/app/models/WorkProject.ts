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
  dimensions?: { x: number; y: number; z: number };
  durationInDays?: number;
  galleryImages: Image[];
  mainImage?: Image;
}
