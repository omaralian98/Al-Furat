import { Component, OnInit, signal } from '@angular/core';
import { TeamMember } from '../../models/TeamMember';
import { TeamMemberService } from '../../services/team-member.service';

@Component({
  selector: 'app-our-team',
  standalone: false,
  templateUrl: './our-team.component.html',
  styleUrl: './our-team.component.css'
})
export class OurTeamComponent implements OnInit {
  members = signal<TeamMember[]>([]);

  constructor(private teamMemberService: TeamMemberService) {
  }

  ngOnInit(): void {
    this.teamMemberService.getTeamMembers()
      .subscribe(
        teamMembers => {
          this.members.set(teamMembers);
        }
    );
  }
}
