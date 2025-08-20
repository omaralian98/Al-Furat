import { Component, Input } from '@angular/core';
import { Platform, SocialLink, TeamMember } from '../../models';
import {
  faFacebook,
  faWhatsapp,
  faLinkedin,
  faInstagram,
  faTwitter,
  faCloudflare,
  IconDefinition,
  faTelegram
} from '@fortawesome/free-brands-svg-icons';


@Component({
  selector: 'app-our-team-card',
  standalone: false,
  templateUrl: './our-team-card.component.html',
  styleUrl: './our-team-card.component.css'
})
export class OurTeamCardComponent {
  @Input() member!: TeamMember;

  handleClick(url: string): void {
    window.open(url, '_blank');
  }

  getProfileImageUrl(): string {
    return this.member.profileImage?.url || '../../../assets/images/No_Image.jpg';
  }

  getProfileImageAlt(): string {
    return this.member.profileImage?.altText || `${this.member.name} profile picture`;
  }

  getSocialIconClass(social: SocialLink): IconDefinition {
    switch (social.platform) {
      case Platform.Facebook:
        return faFacebook;
      case Platform.WhatsApp:
        return faWhatsapp;
      case Platform.Instagram:
        return faInstagram;
      case Platform.Telegram:
        return faTelegram;
      case Platform.Twitter:
        return faTwitter;
      case Platform.LinkedIn:
        return faLinkedin;
      case Platform.Other:
        return faCloudflare;
      default:
        return faCloudflare;
    }
  }

  hasProfileImage(): boolean {
    return !!this.member.profileImage;
  }

  onImageError(event: any): void {
    if (event.target) {
      event.target.src = this.getProfileImageUrl();
    }
  }
}
