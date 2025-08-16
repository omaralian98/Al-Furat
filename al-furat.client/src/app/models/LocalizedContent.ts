import { BaseEntity } from './BaseEntity';

export interface LocalizedContent extends BaseEntity {
  languageCode: string;
  title: string;
  description?: string;
  content?: string;
  metaTitle?: string;
  metaDescription?: string;
  metaKeywords?: string;
} 