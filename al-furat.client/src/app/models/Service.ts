import { BaseEntity } from './BaseEntity';
import { Image } from './Image';
import { LocalizedContent } from './LocalizedContent';

export interface Service extends BaseEntity {
  title: string;
  description?: string;
  content?: string;
  iconClass?: string;
  displayOrder: number;
  isFeatured: boolean;
  slug?: string;
  
  // Navigation properties
  localizedContents: LocalizedContent[];
  
  // Image relationship
  serviceImageId?: number;
  serviceImage?: Image;
} 
 
 
 