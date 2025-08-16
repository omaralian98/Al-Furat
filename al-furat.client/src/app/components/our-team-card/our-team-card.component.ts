import { Component, Input } from '@angular/core';
import { TeamMember } from '../../models/TeamMember';
import { SocialLink } from '../../models/SocialLink';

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
    return this.member.profileImage?.url || '../../../assets/images/founders-pictures/default-profile.jpg';
  }

  getProfileImageAlt(): string {
    return this.member.profileImage?.altText || `${this.member.name} profile picture`;
  }

  getSocialIconClass(social: SocialLink): string {
    return social.iconClass || 'fas fa-link';
  }

  hasProfileImage(): boolean {
    return !!this.member.profileImage;
  }

  onImageError(event: any): void {
    if (event.target) {
      event.target.src = '../../../assets/images/founders-pictures/default-profile.jpg';
    }
  }
}
