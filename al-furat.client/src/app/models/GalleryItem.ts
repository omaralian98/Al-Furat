import { BaseEntity } from './BaseEntity';
import { Image } from './Image';
import { LocalizedContent } from './LocalizedContent';

export interface GalleryItem extends BaseEntity {
  text?: string;
  columnsCount?: number;
  rowsCount?: number;
  displayOrder: number;

  // Self-referencing for sub-items
  parentId?: number;
  parent?: GalleryItem;
  subItems?: GalleryItem[];

  // Navigation properties
  localizedContents: LocalizedContent[];

  // Image relationship
  galleryImageId?: number;
  galleryImage?: Image;
}

export interface GalleryItem {
  order?: number,
  src: string,
  columnsCount?: number,
  rowsCount?: number,
  text?: string,
  subItems?: GalleryItem[],
}
