import {Injectable,} from '@angular/core';
import {Observable, of} from 'rxjs';
import {catchError, map, shareReplay} from 'rxjs/operators';
import {ApiService} from './api.service';
import {NgxMasonryOptions} from 'ngx-masonry';
import {GalleryItem} from '../models';
import {PagedResult} from '../models/PagedResult';
import {QueryParameters} from '../models/QueryParameters';
import {HttpParams} from '@angular/common/http';
import {environment} from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class GalleryService extends ApiService {

  private BaseUrl: string = "/Gallery"

  getGalleryItems(param?: QueryParameters): Observable<PagedResult<GalleryItem>> {
    let params = new HttpParams()
      .set('pageNumber', param?.pageNumber?.toString() || '1')
      .set('pageSize', param?.pageSize?.toString() || '10');

    return this.get<PagedResult<GalleryItem>>(`${this.BaseUrl}`, params).pipe(
      catchError((err) => {
        if (environment.useLocalData) {
          let galleryItem = [] as GalleryItem[];
          for (let i = 1; i <= 40; i++) {
            galleryItem.push(
              {
                galleryImage: {
                  url: `../../assets/images/gallery/${i}.jpg`
                }
              } as GalleryItem)
          }

          return of({
            items: galleryItem,
            totalCount: galleryItem.length,
            pageNumber: 1,
            pageSize: galleryItem.length,
            totalPages: 1,
            hasNextPage: false,
            hasPreviousPage: false,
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

  createGalleryItem(galleryItem: Partial<GalleryItem>): Observable<GalleryItem> {
    return this.post<GalleryItem>(this.BaseUrl, galleryItem);
  }

  updateGalleryItem(galleryItem: GalleryItem): Observable<GalleryItem> {
    return this.put<GalleryItem>(`${this.BaseUrl}/${galleryItem.id}`, galleryItem);
  }

  deleteGalleryItem(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }

  private galleryConfiguration$?: Observable<NgxMasonryOptions>;

  getGalleryConfiguration(): Observable<NgxMasonryOptions> {
    function stripNullishDeep<T>(value: T): T {
      if (Array.isArray(value)) {
        return value
          .map(v => stripNullishDeep(v))
          .filter(v => v !== null && v !== undefined) as unknown as T;
      }
      if (value && typeof value === 'object') {
        const entries = Object.entries(value as Record<string, unknown>)
          .filter(([, v]) => v !== null && v !== undefined)
          .map(([k, v]) => [k, stripNullishDeep(v)]);
        return Object.fromEntries(entries) as T;
      }
      return value;
    }

    if (!this.galleryConfiguration$) {
      this.galleryConfiguration$ = this.get<NgxMasonryOptions>(`${this.BaseUrl}/config`).pipe(
        catchError(() => this.fetchFallbackProfile()),
        map(cfg => stripNullishDeep(cfg) as NgxMasonryOptions),
        shareReplay(1)
      );
    }
    return this.galleryConfiguration$;
  }

  private fetchFallbackProfile(): Observable<NgxMasonryOptions> {
    return of({
      gutter: 3,
      percentPosition: false,
      columnWidth: 270,
      fitWidth: true,
      horizontalOrder: true
    } as NgxMasonryOptions);
  }
}
