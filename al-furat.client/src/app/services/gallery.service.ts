import {Injectable,} from '@angular/core';
import {Observable, of} from 'rxjs';
import {catchError, map, shareReplay, tap} from 'rxjs/operators';
import {ApiService} from './api.service';
import {NgxMasonryOptions} from 'ngx-masonry';
import {CreateGalleryItem, CreateTeamMember, GalleryItem, UpdateGalleryItem, UpdateTeamMember} from '../models';
import {PagedResult} from '../models/PagedResult';
import {QueryParameters} from '../models/QueryParameters';
import {HttpParams} from '@angular/common/http';
import {environment} from '../../environments/environment';
import {GalleryConfiguration} from '../models/GalleryConfiguration';

@Injectable({
  providedIn: 'root'
})
export class GalleryService extends ApiService {

  private BaseUrl: string = "/Gallery"

  getGalleryItems(param?: QueryParameters): Observable<PagedResult<GalleryItem>> {
    let params = this.createHttpParams(param);

    return this.get<PagedResult<GalleryItem>>(`${this.BaseUrl}`, params).pipe(
      catchError((err) => {
        if (environment.useLocalData) {
          const TOTAL_ITEMS = 40;
          const pageNumber = Math.max(1, param?.pageNumber ?? 1);
          const pageSize = Math.max(1, param?.pageSize ?? 10);

          const startIndex = (pageNumber - 1) * pageSize;
          const endIndex = Math.min(TOTAL_ITEMS, startIndex + pageSize);

          const galleryItem: GalleryItem[] = [];
          for (let i = startIndex + 1; i <= endIndex; i++) {
            galleryItem.push({
              displayOrder: i,
              image: {
                url: `assets/images/gallery/${i}.jpg`
              }
            } as GalleryItem);
          }

          const totalPages = Math.ceil(TOTAL_ITEMS / pageSize);

          return of({
            items: galleryItem,
            totalCount: TOTAL_ITEMS,
            pageNumber: pageNumber,
            pageSize: pageSize,
            totalPages: totalPages,
            hasNextPage: pageNumber < totalPages,
            hasPreviousPage: pageNumber > 1,
          } as PagedResult<GalleryItem>);
        } else {
          return of({
            items: [],
            totalCount: 0,
            pageNumber: 0,
            pageSize: 0,
            totalPages: 0,
            hasNextPage: false,
            hasPreviousPage: false,
          } as PagedResult<GalleryItem>);
        }
      })
    );
  }

  getGalleryItemById(id: number): Observable<GalleryItem> {
    return this.get<GalleryItem>(`${this.BaseUrl}/${id}`);
  }

  createGalleryItem(galleryItem: CreateGalleryItem): Observable<GalleryItem> {
    const formData = this.convertToFormData(galleryItem);
    return this.post<GalleryItem>(this.BaseUrl, formData);
  }

  updateGalleryItem(galleryItem: UpdateGalleryItem): Observable<GalleryItem> {
    const formData = this.convertToFormData(galleryItem);
    return this.put<GalleryItem>(`${this.BaseUrl}`, formData);
  }

  deleteGalleryItem(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }

  private convertToFormData(data: Partial<CreateGalleryItem> | UpdateGalleryItem): FormData {
    const formData = new FormData();

    if ('id' in data && data.id) {
      formData.append('id', data.id.toString());
    }
    if (data.displayOrder) {
      formData.append('displayOrder', data.displayOrder.toString());
    }

    if ('id' in data) {
      if (data.existingImage) {
        formData.append(`existingImage.Id`, data.existingImage.id.toString());
        formData.append(`existingImage.Url`, data.existingImage.url);
        formData.append(`existingImage.AltText`, data.existingImage.altText || '');
        formData.append(`existingImage.ContentType`, data.existingImage.contentType);
        formData.append(`existingImage.Caption`, data.existingImage.caption || '');
      }

      if (data.existingSubImages && data.existingSubImages.length > 0) {
        data.existingSubImages.forEach((image, index) => {
          formData.append(`existingSubImages[${index}].Id`, image.id.toString());
          formData.append(`existingSubImages[${index}].Url`, image.url);
          formData.append(`existingSubImages[${index}].AltText`, image.altText || '');
          formData.append(`existingSubImages[${index}].ContentType`, image.contentType);
          formData.append(`existingSubImages[${index}].Caption`, image.caption || '');
        });
      }

      if (data.imageToReplace && data.imageToReplace.file) {
        formData.append('imageToReplace', data.imageToReplace.file);
      }

      if (data.subImagesToAdd && data.subImagesToAdd.length > 0) {
        data.subImagesToAdd.forEach((image, index) => {
          formData.append(`subImagesToAdd`, image.file);
        });
      }
    }
    else {
      if (data.image && data.image.file) {
        formData.append('image', data.image.file);
      }

      if (data.subImages && data.subImages.length > 0) {
        data.subImages.forEach((image, index) => {
          formData.append('subImages', image.file);
        });
      }
    }

    if (data.translations && data.translations.length > 0) {
      data.translations.forEach((translation, index) => {
        formData.append(`Translations[${index}].LanguageCode`, translation.languageCode.toString());
        formData.append(`Translations[${index}].Text`, translation.text);
      });
    }

    return formData;
  }


  private galleryConfiguration$?: Observable<GalleryConfiguration>;

  stripNullishDeep<T>(value: T): T {
    if (Array.isArray(value)) {
      return value
        .map(v => this.stripNullishDeep(v))
        .filter(v => v !== null && v !== undefined) as unknown as T;
    }
    if (value && typeof value === 'object') {
      const entries = Object.entries(value as Record<string, unknown>)
        .filter(([, v]) => v !== null && v !== undefined)
        .map(([k, v]) => [k, this.stripNullishDeep(v)]);
      return Object.fromEntries(entries) as T;
    }
    return value;
  }
  getGalleryConfiguration(): Observable<GalleryConfiguration> {
    if (!this.galleryConfiguration$) {
      this.galleryConfiguration$ = this.get<GalleryConfiguration>(`${this.BaseUrl}/config`).pipe(
        catchError(() => this.fetchFallbackProfile()),
        map(cfg => this.stripNullishDeep(cfg) as GalleryConfiguration),
        shareReplay(1)
      );
    }
    return this.galleryConfiguration$;
  }

  setGalleryConfiguration(config: GalleryConfiguration): Observable<GalleryConfiguration> {
    return this.put<GalleryConfiguration>(`${this.BaseUrl}/config`, config).pipe(
      map(cfg => this.stripNullishDeep(cfg) as GalleryConfiguration),
      tap((updated) => {
        this.galleryConfiguration$ = of(updated).pipe(
          shareReplay({ bufferSize: 1, refCount: true })
        );
      })
    );
  }


  private fetchFallbackProfile(): Observable<GalleryConfiguration> {
    return of({
      pageSize: 20,
      gutter: 3,
      percentPosition: false,
      columnWidth: 270,
      fitWidth: true,
      horizontalOrder: true
    } as GalleryConfiguration);
  }
}
