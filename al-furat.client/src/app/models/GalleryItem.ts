import { BaseEntity } from './BaseEntity';
import {Image, UploadImage} from './Image';
import {SocialLink} from './SocialLink';
import {LanguageCode} from './LanguageCode';

export interface GalleryItem extends BaseEntity {
  text?: string;
  displayOrder?: number;
  image?: Image;
  subImages?: Image[];
  translations?: GalleryItemTranslation[];
}


export interface CreateGalleryItem {
  displayOrder?: number;
  image?: UploadImage;
  subImages?: UploadImage[];
  translations?: GalleryItemTranslation[];
}

export interface UpdateGalleryItem {
  id: number;
  displayOrder?: number;
  existingImage?: Image;
  existingSubImages?: Image[];
  imageToReplace?: UploadImage;
  subImagesToAdd?: UploadImage[];
  translations?: GalleryItemTranslation[];
}

export interface GalleryItemTranslation {
  languageCode: LanguageCode;
  text: string;
}
