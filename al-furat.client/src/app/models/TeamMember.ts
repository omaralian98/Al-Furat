import { SocialLink } from "./SocialLink";

export interface TeamMember {
  name: string,
  role?: string,
  pictureUrl?: string,
  socialLinks: SocialLink[]
}
