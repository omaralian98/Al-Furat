import { BaseEntity } from './BaseEntity';
import {Image, UploadImage} from './Image';
import {LanguageCode} from './LanguageCode';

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
  mainImage?: Image;
  contentBlocks: WorkProjectContentBlock[];
  translations: WorkProjectTranslation[];
}

export interface WorkProjectTranslation {
  languageCode: LanguageCode;
  title: string;
  excerpt?: string;
  description?: string;
  technique?: string;
  materials?: string;
  location?: string;
  contentBlocks?: WorkProjectContentBlock[];
}

export interface CreateWorkProject {
  completionDate?: Date;
  client?: string;
  dimensions?: string;
  durationInDays?: number;
  mainImage?: UploadImage;
  translations: CreateWorkProjectTranslation[];
}

export interface CreateWorkProjectTranslation {
  languageCode: LanguageCode;
  title: string;
  excerpt?: string;
  description?: string;
  technique?: string;
  materials?: string;
  location?: string;
  contentBlocks?: CreateWorkProjectContentBlock[];
}

export interface CreateWorkProjectContentBlock {
  displayOrder: number;
  blockType: ContentBlockType;
  content?: string;
  image?: UploadImage;
}

export interface UpdateWorkProject {
  id: number;
  completionDate?: Date;
  client?: string;
  dimensions?: string;
  durationInDays?: number;
  mainImage?: Image;
  mainImageToReplace?: UploadImage;
  translations: UpdateWorkProjectTranslation[];
}

export interface UpdateWorkProjectTranslation {
  languageCode: LanguageCode;
  title: string;
  excerpt?: string;
  description?: string;
  technique?: string;
  materials?: string;
  location?: string;
  contentBlocks?: UpdateWorkProjectContentBlock[];
}

export interface UpdateWorkProjectContentBlock {
  id: number;
  displayOrder: number;
  blockType: ContentBlockType;
  content?: string;
  existingImage?: Image;
  imageToReplace?: UploadImage;
}

export interface WorkProjectContentBlock {
  id: number;
  displayOrder: number;
  blockType: ContentBlockType;
  content?: string;
  image?: Image;
}

export enum ContentBlockType {
  Text = "Text",
  Image = "Image",
  Link = "Link",
  VideoLink = "VideoLink"
}
