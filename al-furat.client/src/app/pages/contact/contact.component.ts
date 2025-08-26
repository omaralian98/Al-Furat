import {Component, OnInit} from '@angular/core';
import { MessageService } from '../../services/message.service';
import {CompanyProfileService, LanguageService, ToastService} from '../../services';
import { SendMessage } from '../../models/Message';
import {Observable} from 'rxjs';
import {CompanyProfile} from '../../models';

@Component({
  selector: 'app-contact',
  standalone: false,
  templateUrl: './contact.component.html',
  styleUrl: './contact.component.css'
})
export class ContactComponent {

  sending = false;
  sent = false;

  model: SendMessage = {
    name: '',
    email: '',
    messageContent: ''
  };

  profile$: Observable<CompanyProfile>;

  constructor(
    private readonly messageService: MessageService,
    private readonly languageService: LanguageService,
    private readonly companyProfileService: CompanyProfileService,
    private readonly toast: ToastService
  ) {
    this.profile$ = companyProfileService.getCompanyProfile();
  }

  onSubmit(): void {
    if (this.sending) {
      return;
    }
    if (!this.model.messageContent?.trim()) {
      this.toast.showError('Please enter a message.');
      return;
    }
    this.sending = true;
    this.messageService.sendMessage(this.model).subscribe({
      next: _ => {
        this.sending = false;
        this.sent = true;
        this.toast.showSuccess(this.languageService.translate.instant('CONTACT.FORM.SENT'));
        this.model = { name: '', email: '', messageContent: '' };
      },
      error: _ => {
        this.sending = false;
        this.toast.showError('Failed to send message. Please try again.');
      }
    });
  }
}
