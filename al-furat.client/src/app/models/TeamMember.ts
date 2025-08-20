import { BaseEntity } from './BaseEntity';
import { Image } from './Image';
import { SocialLink } from './SocialLink';

export interface TeamMember extends BaseEntity {
  id: number;
  name: string;
  role?: string;
  bio?: string;
  email: string;
  phone?: string;
  socialLinks: SocialLink[];
  profileImage?: Image;
}
