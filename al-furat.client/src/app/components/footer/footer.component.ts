import {Component, OnInit} from '@angular/core';
import {
  faFacebook,
  faWhatsapp,
  IconDefinition, faInstagram, faTelegram, faXTwitter, faLinkedin, faCloudflare
} from '@fortawesome/free-brands-svg-icons'
import {CompanyProfileService} from '../../services';
import {CompanyProfile, Platform, SocialLink} from '../../models';

@Component({
  selector: 'app-footer',
  standalone: false,
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.css'
})
export class FooterComponent implements OnInit {
  profile!: CompanyProfile;

  constructor(private companyProfileService: CompanyProfileService) {
  }

  ngOnInit(): void {
    this.companyProfileService.getCompanyProfile()
      .subscribe(
        x => this.profile = x
      );
  }


  getSocialIcon(social: SocialLink): IconDefinition {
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
        return faXTwitter;
      case Platform.LinkedIn:
        return faLinkedin;
      case Platform.Other:
        return faCloudflare;
      default:
        return faCloudflare;
    }
  }

  getSocialIconClass(social: SocialLink): string {
    switch (social.platform) {
      case Platform.Facebook:
        return Platform.Facebook.toLowerCase();
      case Platform.WhatsApp:
        return Platform.WhatsApp.toLowerCase();
      case Platform.Instagram:
        return Platform.Instagram.toLowerCase();
      case Platform.Telegram:
        return Platform.Telegram.toLowerCase();
      case Platform.Twitter:
        return Platform.Twitter.toLowerCase();
      case Platform.LinkedIn:
        return Platform.LinkedIn.toLowerCase();
      case Platform.Other:
        return ''
      default:
        return ''
    }
  }

  openLink(url: string) {
    window.open(url, '_blank');
  }
}
