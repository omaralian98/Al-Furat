import { Component, OnInit } from '@angular/core';
import { faXTwitter, faFacebook, faWhatsapp, faFacebookMessenger, IconDefinition } from '@fortawesome/free-brands-svg-icons'

@Component({
  selector: 'app-footer',
  standalone: false,
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.css'
})
export class FooterComponent implements OnInit {
  icons: IconDefinition[] = [];

  ngOnInit(): void {
    this.icons.push(faXTwitter);
    this.icons.push(faFacebook);
    this.icons.push(faWhatsapp);
    this.icons.push(faFacebookMessenger);
  }
}
