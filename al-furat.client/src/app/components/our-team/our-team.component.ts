import { Component, OnInit } from '@angular/core';
import { TeamMember } from '../../models/TeamMember';
import { SocialLink } from '../../models/SocialLink';
import { faFacebook, faWhatsapp, faFacebookMessenger, faLinkedin, faInstagram, faTwitter } from '@fortawesome/free-brands-svg-icons';

@Component({
  selector: 'app-our-team',
  standalone: false,
  templateUrl: './our-team.component.html',
  styleUrl: './our-team.component.css'
})
export class OurTeamComponent implements OnInit {
  members: TeamMember[] = [];

  ngOnInit(): void {

  }
}
