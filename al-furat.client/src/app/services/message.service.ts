import {Injectable} from '@angular/core';
import {Observable, of} from 'rxjs';
import {CompanyProfile, LanguageCode, Platform, SetCompanyProfile} from '../models';
import {ApiService} from './api.service';
import {HttpClient} from '@angular/common/http';
import {LanguageService} from './language.service';
import {ToastService} from './toast.service';
import {catchError, shareReplay} from 'rxjs/operators';
import {Message, SendMessage} from '../models/Message';

@Injectable({
  providedIn: 'root'
})
export class MessageService extends ApiService {

  private BaseUrl: string = "/Message"

  sendMessage(messageToSend: SendMessage): Observable<Message> {
    return this.post<Message>(this.BaseUrl, messageToSend);
  }
}
