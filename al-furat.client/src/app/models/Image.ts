import { BaseEntity } from './BaseEntity';

export interface Image extends BaseEntity {
  fileName: string;
  filePath: string;
  category: string;
  altText?: string;
  caption?: string;
  fileSize: number;
  contentType: string;
  entityId?: number;
  entityType?: string;
  displayOrder: number;
  url: string;
} 