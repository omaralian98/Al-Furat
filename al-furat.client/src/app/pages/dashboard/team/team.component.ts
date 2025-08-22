import { Component, OnInit } from '@angular/core';
import { TeamMemberService } from '../../../services/team-member.service';
import { TeamMember } from '../../../models/TeamMember';

@Component({
  selector: 'app-team',
  templateUrl: './team.component.html',
  styleUrls: ['./team.component.css'],
  standalone: false
})
export class TeamComponent implements OnInit {
  teamMembers: TeamMember[] = [];
  isLoading = true;
  showAddForm = false;
  editingMember: TeamMember | null = null;

  newMember: Partial<TeamMember> = {
    name: '',
    role: '',
    bio: '',
    email: '',
    phone: '',
    socialLinks: []
  };

  constructor(private teamMemberService: TeamMemberService) {}

  ngOnInit(): void {
    this.loadTeamMembers();
  }

  loadTeamMembers(): void {
    this.isLoading = true;
    this.teamMemberService.getTeamMembers().subscribe({
      next: (members) => {
        this.teamMembers = members;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading team members:', error);
        this.isLoading = false;
      }
    });
  }

  showAddMemberForm(): void {
    this.showAddForm = true;
    this.editingMember = null;
    this.resetForm();
  }

  showEditMemberForm(member: TeamMember): void {
    this.editingMember = { ...member };
    this.newMember = { ...member };
    this.showAddForm = true;
  }

  cancelForm(): void {
    this.showAddForm = false;
    this.editingMember = null;
    this.resetForm();
  }

  saveMember(): void {
    if (this.editingMember) {
      this.updateMember();
    } else {
      this.createMember();
    }
  }

  createMember(): void {
    const member = this.newMember as TeamMember;
    this.teamMemberService.createTeamMember(member).subscribe({
      next: (createdMember) => {
        this.teamMembers.push(createdMember);
        this.showAddForm = false;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error creating team member:', error);
      }
    });
  }

  updateMember(): void {
    if (!this.editingMember) return;

    const member = { ...this.editingMember, ...this.newMember };
    this.teamMemberService.updateTeamMember(member).subscribe({
      next: (updatedMember) => {
        const index = this.teamMembers.findIndex(m => m.id === updatedMember.id);
        if (index !== -1) {
          this.teamMembers[index] = updatedMember;
        }
        this.showAddForm = false;
        this.editingMember = null;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error updating team member:', error);
      }
    });
  }

  deleteMember(memberId: number): void {
    if (confirm('Are you sure you want to delete this team member?')) {
      this.teamMemberService.deleteTeamMember(memberId).subscribe({
        next: () => {
          this.teamMembers = this.teamMembers.filter(m => m.id !== memberId);
        },
        error: (error) => {
          console.error('Error deleting team member:', error);
        }
      });
    }
  }

  private resetForm(): void {
    this.newMember = {
      name: '',
      role: '',
      bio: '',
      email: '',
      phone: '',
      socialLinks: []
    };
  }
}
