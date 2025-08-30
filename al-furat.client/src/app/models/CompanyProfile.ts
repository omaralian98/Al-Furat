import {SocialLink} from './SocialLink';
import {LanguageCode} from './LanguageCode';

export interface CompanyProfile {
  email?: string;
  phone?: string;
  name?: string;
  location?: string;
  socialLinks: SocialLink[];
  translations: CompanyProfileTranslation[]
}


export interface SetCompanyProfile {
  email?: string;
  phone?: string;
  translations: CompanyProfileTranslation[];
  socialLinks: SocialLink[];
}


export interface CompanyProfileTranslation {
  languageCode: LanguageCode;
  name?: string;
  location?: string;
}
