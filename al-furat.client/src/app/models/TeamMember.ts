import { BaseEntity } from './BaseEntity';
import { Image } from './Image';
import { LocalizedContent } from './LocalizedContent';
import { SocialLink } from './SocialLink';

export interface TeamMember extends BaseEntity {
  name: string;
  role?: string;
  bio?: string;
  email: string;
  phone?: string;
  displayOrder: number;
  
  // Navigation properties
  socialLinks: SocialLink[];
  localizedContents: LocalizedContent[];
  
  // Image relationship
  profileImageId?: number;
  profileImage?: Image;
}
