import {Component, OnInit, signal} from '@angular/core';
import {faEdit, faPlus, faTrash, faTimes} from '@fortawesome/free-solid-svg-icons';
import {TranslateService} from '@ngx-translate/core';
import {ToastService, UserService} from '../../../services';
import {User, RegisterRequest, UpdateUser, PagedResult} from '../../../models';

@Component({
  selector: 'app-dashboard-users',
  templateUrl: './dashboard-users.component.html',
  styleUrls: ['./dashboard-users.component.css', '../dashboard.component.css'],
  standalone: false
})
export class DashboardUsersComponent implements OnInit {
  users: User[] = [];
  pageNumber = 1;
  pageSize = 20;

  isLoading = signal<boolean>(true);
  errorMessage = signal<string | undefined>(undefined);

  showAddForm = signal<boolean>(false);
  editingUser: User | null = null;

  newUser: { username: string; password: string } = {
    username: '',
    password: ''
  };

  editModel:
    | {
    id: number;
    currentUsername: string;
    currentPassword: string;
    confirmCurrentPassword: string;
    newUsername: string;
    newPassword: string;
  }
    | null = null;

  formErrors: string[] = [];
  isSubmitting = signal<boolean>(false);

  protected readonly addIcon = faPlus;
  protected readonly editIcon = faEdit;
  protected readonly deleteIcon = faTrash;
  protected readonly closeIcon = faTimes;

  constructor(
    private userService: UserService,
    private toastService: ToastService,
    private translateService: TranslateService
  ) {
  }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.isLoading.set(true);
    this.errorMessage.set(undefined);

    this.userService.list({pageNumber: this.pageNumber, pageSize: this.pageSize}).subscribe({
      next: (paged: PagedResult<User>) => {
        this.users = paged.items;
        this.isLoading.set(false);
      },
      error: (err) => {
        this.isLoading.set(false);
        this.errorMessage.set(err?.message || this.translateService.instant('DASHBOARD.USERS.MESSAGES.LOAD_ERROR'));
        this.toastService.showError('DASHBOARD.USERS.MESSAGES.LOAD_ERROR');
      }
    });
  }

  showAddUserForm(): void {
    this.showAddForm.set(true);
    this.editingUser = null;
    this.editModel = null;
    this.initializeForm();
  }

  showEditUserForm(user: User): void {
    this.editingUser = user;
    this.showAddForm.set(true);
    this.editModel = {
      id: user.id!,
      currentUsername: user.username ?? '',
      currentPassword: '',
      confirmCurrentPassword: '',
      newUsername: '',
      newPassword: ''
    };
    this.formErrors = [];
  }

  cancelForm(): void {
    this.showAddForm.set(false);
    this.editingUser = null;
    this.editModel = null;
    this.initializeForm();
  }

  saveUser(): void {
    if (!this.validateForm()) return;

    this.isSubmitting.set(true);

    if (this.editingUser && this.editModel) {
      this.updateUser();
    } else {
      this.createUser();
    }
  }

  private createUser(): void {
    const payload: RegisterRequest = {
      username: this.newUser.username.trim(),
      password: this.newUser.password.trim()
    };

    this.userService.register(payload).subscribe({
      next: (created) => {
        this.users.push(created);
        this.toastService.showSuccess('DASHBOARD.USERS.MESSAGES.CREATED_SUCCESS');
        this.showAddForm.set(false);
        this.initializeForm();
        this.isSubmitting.set(false);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.toastService.showError('DASHBOARD.USERS.MESSAGES.CREATE_ERROR');
        this.formErrors = [err?.error?.message || this.translateService.instant('DASHBOARD.USERS.MESSAGES.CREATE_ERROR')];
      }
    });
  }

  private updateUser(): void {
    if (!this.editingUser || !this.editModel) return;

    const hasNewUsername = this.editModel.newUsername.trim().length > 0 && this.editModel.newUsername.trim() !== this.editModel.currentUsername;
    const hasNewPassword = this.editModel.newPassword.trim().length > 0;

    const payload: UpdateUser = {
      id: this.editModel.id,
      newUsername: hasNewUsername ? this.editModel.newUsername.trim() : undefined,
      newPassword: hasNewPassword ? this.editModel.newPassword.trim() : undefined,
      currentPassword: this.editModel.currentPassword.trim()
    };

    this.userService.updateUser(payload).subscribe({
      next: (updated) => {
        const idx = this.users.findIndex(u => u.id === updated.id);
        if (idx !== -1) this.users[idx] = updated;
        this.toastService.showSuccess('DASHBOARD.USERS.MESSAGES.UPDATED_SUCCESS');
        this.showAddForm.set(false);
        this.editingUser = null;
        this.editModel = null;
        this.initializeForm();
        this.isSubmitting.set(false);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.toastService.showError('DASHBOARD.USERS.MESSAGES.UPDATE_ERROR');
        this.formErrors = [err?.error?.message || this.translateService.instant('DASHBOARD.USERS.MESSAGES.UPDATE_ERROR')];
      }
    });
  }

  deleteUser(id: number): void {
    if (!confirm(this.translateService.instant('DASHBOARD.USERS.CONFIRM_DELETE'))) return;

    this.userService.deleteUser(id).subscribe({
      next: () => {
        this.users = this.users.filter(u => u.id !== id);
        this.toastService.showSuccess('DASHBOARD.USERS.MESSAGES.DELETED_SUCCESS');
      },
      error: () => {
        this.toastService.showError('DASHBOARD.USERS.MESSAGES.DELETE_ERROR');
      }
    });
  }

  private validateForm(): boolean {
    this.formErrors = [];

    if (this.editingUser && this.editModel) {
      if (!this.editModel.currentPassword.trim()) {
        this.formErrors.push(this.translateService.instant('DASHBOARD.USERS.VALIDATIONS.CURRENT_PASSWORD_REQUIRED'));
      }
      if (this.editModel.currentPassword.trim() !== this.editModel.confirmCurrentPassword.trim()) {
        this.formErrors.push(this.translateService.instant('DASHBOARD.USERS.VALIDATIONS.CURRENT_PASSWORD_CONFIRM'));
      }

      if (this.editModel.newPassword.trim().length > 0 && this.editModel.newPassword.trim() === this.editModel.currentPassword.trim()) {
        this.formErrors.push(this.translateService.instant('DASHBOARD.USERS.VALIDATIONS.NEW_PASSWORD_DIFFERENT'));
      }

      return this.formErrors.length === 0;
    }

    if (!this.newUser.username.trim()) {
      this.formErrors.push(this.translateService.instant('DASHBOARD.USERS.VALIDATIONS.USERNAME_REQUIRED'));
    }
    if (!this.newUser.password.trim()) {
      this.formErrors.push(this.translateService.instant('DASHBOARD.USERS.VALIDATIONS.PASSWORD_REQUIRED'));
    }

    return this.formErrors.length === 0;
  }

  private initializeForm(): void {
    this.newUser = {username: '', password: ''};
    this.editModel = null;
    this.formErrors = [];
    this.isSubmitting.set(false);
  }
}
