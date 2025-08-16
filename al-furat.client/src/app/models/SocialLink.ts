import { BaseEntity } from './BaseEntity';

export interface SocialLink extends BaseEntity {
  platform: string;
  url: string;
  iconClass?: string;
  displayOrder: number;
  teamMemberId: number;
}
