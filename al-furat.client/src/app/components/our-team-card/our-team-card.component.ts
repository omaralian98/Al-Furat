import { Component, Input } from '@angular/core';
import { TeamMember } from '../../models/TeamMember';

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
}
