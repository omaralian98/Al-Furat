import { Component, OnInit } from '@angular/core';
import { TeamMember } from '../../models/TeamMember';
import { faFacebook, faWhatsapp, faFacebookMessenger, IconDefinition } from '@fortawesome/free-brands-svg-icons'


@Component({
  selector: 'app-our-team',
  standalone: false,
  templateUrl: './our-team.component.html',
  styleUrl: './our-team.component.css'
})
export class OurTeamComponent implements OnInit {
  members: TeamMember[] = [];

  ngOnInit(): void {
    this.members.push({
      name: "Samir Al-Alyan",
      role: "Founder",
      pictureUrl: '../../../assets/images/founders-pictures/samir.jpg',
      socialLinks: [
        { icon: faFacebook, link: "https://www.facebook.com/profile.php?id=100002105857162" },
        { icon: faWhatsapp, link: 'https://wa.me/qr/2C6ERMFAUPJXK1' }
      ]
    });

    this.members.push({
      name: "Saeed Al-Alyan",
      role: "Founder",
      pictureUrl: '../../../assets/images/founders-pictures/saeed.jpg',
      socialLinks: [{ icon: faFacebook, link: "https://www.facebook.com/saeed.alian35" }]
    });

    this.members.push({
      name: "Suleiman Al-Alyan",
      role: "Founder",
      pictureUrl: '../../../assets/images/founders-pictures/suleiman.jpg',
      socialLinks: [{ icon: faFacebook, link: "https://www.facebook.com/profile.php?id=100010629821723" }]
    });

    this.members.push({
      name: "Salim Al-Alyan",
      role: "Founder",
      pictureUrl: '../../../assets/images/founders-pictures/salim.jpg',
      socialLinks: [{ icon: faFacebook, link: "https://www.facebook.com/salim.alayan.3" }]
    });
  }
}
