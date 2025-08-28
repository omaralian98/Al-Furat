import {BaseEntity} from './BaseEntity';
import {Image, UploadImage} from './Image';
import {SocialLink} from './SocialLink';
import {LanguageCode} from './LanguageCode';

export interface TeamMember extends BaseEntity {
  id: number;
  name: string;
  role?: string;
  bio?: string;
  email: string;
  phone?: string;
  socialLinks: SocialLink[];
  profileImage?: Image;
  translations?: TeamMemberTranslation[];
}

export interface CreateTeamMember {
  email?: string;
  phone?: string;
  socialLinks?: SocialLink[];
  profileImage?: UploadImage;
  translations?: TeamMemberTranslation[];
}

export interface UpdateTeamMember extends CreateTeamMember{
  id: number;
}

export interface TeamMemberTranslation {
  languageCode: LanguageCode;
  name: string;
  role?: string;
  bio?: string;
}
