import { Component, OnInit } from '@angular/core';
import { TeamMember } from '../../models/TeamMember';
import { faFacebook, faWhatsapp, faLinkedin, faInstagram, faTwitter } from '@fortawesome/free-brands-svg-icons';

@Component({
  selector: 'app-team',
  standalone: false,
  templateUrl: './team.component.html',
  styleUrl: './team.component.css'
})
export class TeamComponent implements OnInit {
  founders: TeamMember[] = [];
  craftsmen: TeamMember[] = [];
  management: TeamMember[] = [];

  ngOnInit(): void {
    this.loadFounders();
    this.loadCraftsmen();
    this.loadManagement();
  }

  private loadFounders(): void {
    this.founders = [
      {
        name: "Samir Al-Alyan",
        role: "Co-Founder & Master Craftsman",
        pictureUrl: '../../../assets/images/founders-pictures/samir.jpg',
        socialLinks: [
          { icon: faFacebook, link: "https://www.facebook.com/profile.php?id=100002105857162" },
          { icon: faWhatsapp, link: 'https://wa.me/qr/2C6ERMFAUPJXK1' }
        ]
      },
      {
        name: "Saeed Al-Alyan",
        role: "Co-Founder & Design Director",
        pictureUrl: '../../../assets/images/founders-pictures/saeed.jpg',
        socialLinks: [
          { icon: faFacebook, link: "https://www.facebook.com/saeed.alian35" },
          { icon: faLinkedin, link: "https://linkedin.com/in/saeed-alyan" }
        ]
      },
      {
        name: "Suleiman Al-Alyan",
        role: "Co-Founder & Operations Manager",
        pictureUrl: '../../../assets/images/founders-pictures/suleiman.jpg',
        socialLinks: [
          { icon: faFacebook, link: "https://www.facebook.com/profile.php?id=100010629821723" },
          { icon: faInstagram, link: "https://instagram.com/suleiman_alyan" }
        ]
      },
      {
        name: "Salim Al-Alyan",
        role: "Co-Founder & Business Development",
        pictureUrl: '../../../assets/images/founders-pictures/salim.jpg',
        socialLinks: [
          { icon: faFacebook, link: "https://www.facebook.com/salim.alayan.3" },
          { icon: faTwitter, link: "https://twitter.com/salim_alyan" }
        ]
      }
    ];
  }

  private loadCraftsmen(): void {
    this.craftsmen = [
      {
        name: "Ahmad Hassan",
        role: "Master Mosaic Artist",
        pictureUrl: '../../../assets/images/team/ahmad-hassan.jpg',
        socialLinks: [
          { icon: faFacebook, link: "https://facebook.com/ahmad.hassan.mosaic" },
          { icon: faInstagram, link: "https://instagram.com/ahmad_mosaic_art" }
        ]
      },
      {
        name: "Fatima Al-Zahra",
        role: "Inlay Specialist",
        pictureUrl: '../../../assets/images/team/fatima-alzahra.jpg',
        socialLinks: [
          { icon: faInstagram, link: "https://instagram.com/fatima_inlay_art" }
        ]
      },
      {
        name: "Omar Khalil",
        role: "Wood Carving Master",
        pictureUrl: '../../../assets/images/team/omar-khalil.jpg',
        socialLinks: [
          { icon: faFacebook, link: "https://facebook.com/omar.khalil.woodwork" },
          { icon: faLinkedin, link: "https://linkedin.com/in/omar-khalil-craftsman" }
        ]
      }
    ];
  }

  private loadManagement(): void {
    this.management = [
      {
        name: "Layla Mansour",
        role: "Marketing Director",
        pictureUrl: '../../../assets/images/team/layla-mansour.jpg',
        socialLinks: [
          { icon: faLinkedin, link: "https://linkedin.com/in/layla-mansour" },
          { icon: faTwitter, link: "https://twitter.com/layla_mansour" }
        ]
      },
      {
        name: "Yussef Nader",
        role: "Quality Assurance Manager",
        pictureUrl: '../../../assets/images/team/yussef-nader.jpg',
        socialLinks: [
          { icon: faLinkedin, link: "https://linkedin.com/in/yussef-nader" }
        ]
      },
      {
        name: "Nour Al-Din",
        role: "Customer Relations Manager",
        pictureUrl: '../../../assets/images/team/nour-aldin.jpg',
        socialLinks: [
          { icon: faFacebook, link: "https://facebook.com/nour.aldin.customer" },
          { icon: faWhatsapp, link: "https://wa.me/+963123456789" }
        ]
      }
    ];
  }
}
