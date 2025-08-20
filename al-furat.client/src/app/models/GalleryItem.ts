import { BaseEntity } from './BaseEntity';
import { Image } from './Image';

export interface GalleryItem extends BaseEntity {
  text?: string;
  columnsCount?: number;
  rowsCount?: number;
  displayOrder: number;
  galleryImage?: Image;
  subItems?: GalleryItem[];
}
