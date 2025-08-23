import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { Toast } from '../models/toast';
import { TranslateService } from '@ngx-translate/core';

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  private toastsSubject = new BehaviorSubject<Toast[]>([]);
  public toasts$: Observable<Toast[]> = this.toastsSubject.asObservable();

  constructor(private translateService: TranslateService) {}

  showSuccess(message: string, title?: string, duration: number = 5000): void {
    this.showToast('success', message, title, duration);
  }

  showError(message: string, title?: string, duration: number = 8000): void {
    this.showToast('error', message, title, duration);
  }

  showWarning(message: string, title?: string, duration: number = 6000): void {
    this.showToast('warning', message, title, duration);
  }

  showInfo(message: string, title?: string, duration: number = 5000): void {
    this.showToast('info', message, title, duration);
  }

  private showToast(type: 'success' | 'error' | 'warning' | 'info', message: string, title?: string, duration: number = 5000): void {
    // Translate the message if it's a translation key
    const translatedMessage = this.translateService.instant(message);
    const translatedTitle = title ? this.translateService.instant(title) : undefined;
    
    const toast: Toast = {
      id: this.generateId(),
      type,
      title: translatedTitle,
      message: translatedMessage,
      duration,
      timestamp: new Date()
    };

    const currentToasts = this.toastsSubject.value;
    this.toastsSubject.next([...currentToasts, toast]);

    // Auto-remove toast after duration
    if (duration > 0) {
      setTimeout(() => {
        this.removeToast(toast.id);
      }, duration);
    }
  }

  removeToast(id: string): void {
    const currentToasts = this.toastsSubject.value;
    const filteredToasts = currentToasts.filter(toast => toast.id !== id);
    this.toastsSubject.next(filteredToasts);
  }

  clearAll(): void {
    this.toastsSubject.next([]);
  }

  private generateId(): string {
    return Math.random().toString(36).substr(2, 9);
  }
}
