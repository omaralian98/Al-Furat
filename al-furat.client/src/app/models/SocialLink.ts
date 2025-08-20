import { BaseEntity } from './BaseEntity';
import { Platform } from './Platform';

export interface SocialLink extends BaseEntity {
  platform: Platform;
  url: string;
}
