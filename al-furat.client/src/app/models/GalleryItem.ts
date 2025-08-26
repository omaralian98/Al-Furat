import { BaseEntity } from './BaseEntity';
import { Image } from './Image';

export interface GalleryItem extends BaseEntity {
  text?: string;
  displayOrder: number;
  galleryImage?: Image;
}
