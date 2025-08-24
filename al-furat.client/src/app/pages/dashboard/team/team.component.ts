import { Component, OnInit } from '@angular/core';
import { faEdit, faImages, faPlus, faTrash, faUsers, faTimes, faLink, faUpload, faGlobe } from '@fortawesome/free-solid-svg-icons';
import { TranslateService } from '@ngx-translate/core';
import { TeamMemberService } from '../../../services';
import { CreateTeamMember, UpdateTeamMember, TeamMember, TeamMemberTranslation, SocialLink, Platform, LanguageCode } from '../../../models';
import { UploadImage } from '../../../models/Image';
import { ToastService } from '../../../services/toast.service';

@Component({
  selector: 'app-team',
  templateUrl: './team.component.html',
  styleUrls: ['./team.component.css', '../dashboard.component.css'],
  standalone: false
})
export class TeamComponent implements OnInit {
  teamMembers: TeamMember[] = [];
  isLoading = true;
  hasError = false;
  errorMessage = '';
  showAddForm = false;
  editingMember: TeamMember | null = null;

  newMember: Partial<CreateTeamMember> = {
    email: '',
    phone: '',
    socialLinks: [],
    profileImage: undefined,
    translations: []
  };

  uploadImage: UploadImage | null = null;
  imagePreviewUrl: string | null = null;

  languages = Object.values(LanguageCode).filter(value => typeof value === 'string');
  platforms = Object.values(Platform).filter(value => typeof value === 'string');

  LanguageCode = LanguageCode;
  Platform = Platform;

  formErrors: string[] = [];
  isSubmitting = false;

  constructor(
    private teamMemberService: TeamMemberService,
    private toastService: ToastService,
    private translateService: TranslateService
  ) {}

  ngOnInit(): void {
    this.loadTeamMembers();
    this.initializeForm();
  }

  loadTeamMembers(): void {
    this.isLoading = true;
    this.hasError = false;
    this.errorMessage = '';

    this.teamMemberService.getTeamMembers().subscribe({
      next: (members) => {
        this.teamMembers = members;
        this.isLoading = false;
        this.hasError = false;
      },
      error: (error) => {
        this.isLoading = false;
        this.hasError = true;
        this.errorMessage = error.message || 'Failed to load team members';
        this.toastService.showError('DASHBOARD.TEAM.MESSAGES.LOAD_ERROR');
      }
    });
  }

  retryLoad(): void {
    this.loadTeamMembers();
  }

  showAddMemberForm(): void {
    this.showAddForm = true;
    this.editingMember = null;
    this.initializeForm();
  }

  showEditMemberForm(member: TeamMember): void {
    this.editingMember = member;
    this.showAddForm = true;

    this.newMember = {
      email: member.email,
      phone: member.phone,
      socialLinks: member.socialLinks || [],
      profileImage: undefined,
      translations: [
        {
          languageCode: LanguageCode.En,
          name: member.name || '',
          role: member.role || '',
          bio: member.bio || ''
        }
      ]
    };

    if (member.profileImage) {
      this.imagePreviewUrl = member.profileImage.url;
    } else {
      this.imagePreviewUrl = null;
    }
    this.uploadImage = null;
  }

  cancelForm(): void {
    this.showAddForm = false;
    this.editingMember = null;
    this.initializeForm();
  }

  saveMember(): void {
    if (this.validateForm()) {
      this.isSubmitting = true;

      if (this.editingMember) {
        this.updateMember();
      } else {
        this.createMember();
      }
    }
  }

  createMember(): void {
    const memberData: CreateTeamMember = {
      email: this.newMember.email || '',
      phone: this.newMember.phone,
      socialLinks: this.newMember.socialLinks || [],
      profileImage: this.uploadImage || undefined,
      translations: this.newMember.translations || []
    };

    this.teamMemberService.createTeamMember(memberData).subscribe({
      next: (createdMember) => {
        this.teamMembers.push(createdMember);
        this.showAddForm = false;
        this.initializeForm();
        this.isSubmitting = false;
        this.toastService.showSuccess('DASHBOARD.TEAM.MESSAGES.CREATED_SUCCESS');
      },
      error: (error) => {
        this.isSubmitting = false;
        this.toastService.showError('DASHBOARD.TEAM.MESSAGES.CREATE_ERROR');
      }
    });
  }

  updateMember(): void {
    if (!this.editingMember) return;

    const memberData: UpdateTeamMember = {
      id: this.editingMember.id!,
      email: this.newMember.email,
      phone: this.newMember.phone,
      socialLinks: this.newMember.socialLinks || [],
      profileImage: this.uploadImage || undefined,
      translations: this.newMember.translations || []
    };

    this.teamMemberService.updateTeamMember(memberData).subscribe({
      next: (updatedMember) => {
        const index = this.teamMembers.findIndex(m => m.id === updatedMember.id);
        if (index !== -1) {
          this.teamMembers[index] = updatedMember;
        }
        this.showAddForm = false;
        this.editingMember = null;
        this.initializeForm();
        this.isSubmitting = false;
        this.toastService.showSuccess('DASHBOARD.TEAM.MESSAGES.UPDATED_SUCCESS');
      },
      error: (error) => {
        this.isSubmitting = false;
        this.toastService.showError('DASHBOARD.TEAM.MESSAGES.UPDATE_ERROR');
      }
    });
  }

  deleteMember(memberId: number): void {
    if (confirm('Are you sure you want to delete this team member?')) {
      this.teamMemberService.deleteTeamMember(memberId).subscribe({
        next: () => {
          this.teamMembers = this.teamMembers.filter(m => m.id !== memberId);
          this.toastService.showSuccess('DASHBOARD.TEAM.MESSAGES.DELETED_SUCCESS');
        },
        error: (error) => {
          this.toastService.showError('DASHBOARD.TEAM.MESSAGES.DELETE_ERROR');
        }
      });
    }
  }

  addTranslation(): void {
    this.newMember.translations!.push({
      languageCode: LanguageCode.En,
      name: '',
      role: '',
      bio: ''
    });
  }

  removeTranslation(index: number): void {
    if (this.newMember.translations!.length > 1) {
      this.newMember.translations!.splice(index, 1);
    }
  }

  addSocialLink(): void {
    this.newMember.socialLinks!.push({
      platform: Platform.Other,
      url: ''
    } as SocialLink);
  }

  removeSocialLink(index: number): void {
    this.newMember.socialLinks!.splice(index, 1);
  }

  onImageUpload(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.uploadImage = {
        file: file,
        altText: file.name,
        caption: `Profile image for team member`
      };

      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.imagePreviewUrl = e.target.result;
      };
      reader.readAsDataURL(file);
    }
  }

  removeProfileImage(): void {
    this.uploadImage = null;
    this.imagePreviewUrl = null;
  }

  private validateForm(): boolean {
    this.formErrors = [];

    if (!this.newMember.translations || this.newMember.translations.length === 0) {
      this.formErrors.push('At least one translation is required');
    } else {
      const hasValidTranslation = this.newMember.translations.some(t =>
        t.name && t.name.trim().length > 0
      );
      if (!hasValidTranslation) {
        this.formErrors.push('At least one translation must have a valid name');
      }
    }

    // Email is required for creation but optional for updates
    if (!this.editingMember && (!this.newMember.email || !this.newMember.email.trim())) {
      this.formErrors.push('Email is required');
    }

    if (this.newMember.socialLinks) {
      const invalidSocialLinks = this.newMember.socialLinks.filter(link =>
        !link.url || !link.url.trim()
      );
      if (invalidSocialLinks.length > 0) {
        this.formErrors.push('All social links must have valid URLs');
      }
    }

    return this.formErrors.length === 0;
  }

  private initializeForm(): void {
    this.newMember = {
      email: '',
      phone: '',
      socialLinks: [],
      profileImage: undefined,
      translations: [
        {
          languageCode: LanguageCode.En,
          name: '',
          role: '',
          bio: ''
        }
      ]
    };
    this.uploadImage = null;
    this.imagePreviewUrl = null;
    this.formErrors = [];
    this.isSubmitting = false;
  }

  getLanguageName(code: LanguageCode): string {
    return this.translateService.instant(`DASHBOARD.TEAM.LANGUAGES.${code === LanguageCode.Ar ? 'ARABIC' : 'ENGLISH'}`);
  }

  getPlatformName(platform: Platform): string {
    const platformKey = platform.toString().toUpperCase();
    return this.translateService.instant(`DASHBOARD.TEAM.PLATFORMS.${platformKey}`);
  }

  protected readonly addIcon = faPlus;
  protected readonly editIcon = faEdit;
  protected readonly deleteIcon = faTrash;
  protected readonly closeIcon = faTimes;
  protected readonly usersIcon = faUsers;
  protected readonly linkIcon = faLink;
  protected readonly uploadIcon = faUpload;
  protected readonly globeIcon = faGlobe;
}
