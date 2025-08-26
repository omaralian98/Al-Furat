import {Component, OnInit, signal, ViewChild} from '@angular/core';
import {GalleryItem} from '../../models';
import {GalleryService, ToastService} from '../../services';
import {NgxMasonryComponent, NgxMasonryOptions} from 'ngx-masonry';
import {of} from 'rxjs';
import {catchError, tap} from 'rxjs/operators';
import {PagedResult} from '../../models/PagedResult';

@Component({
  selector: 'app-gallery',
  standalone: false,
  templateUrl: './gallery.component.html',
  styleUrl: './gallery.component.css'
})
export class GalleryComponent implements OnInit {
  @ViewChild(NgxMasonryComponent) masonry!: NgxMasonryComponent;

  items = signal<GalleryItem[]>([]);
  isLoading = signal<boolean>(true);

  masonryOptions: NgxMasonryOptions | undefined;

  page = 1;
  readonly pageSize = 10;
  isLoadingMore = signal<boolean>(false);
  endReached = signal<boolean>(false);

  constructor(private galleryService: GalleryService, private toastService: ToastService) {
  }

  ngOnInit(): void {
    this.isLoading.set(true);

    this.galleryService.getGalleryConfiguration().pipe(
      tap((config) => {
        this.masonryOptions = config;
      }),
      catchError((err) => {
        this.toastService.showError(err?.toString?.() ?? 'Failed to load gallery configuration');
        return of(undefined);
      })
    ).subscribe(() => {
      this.isLoading.set(false);
      this.loadNextPage();
    });
  }

  loadNextPage(): void {
    if (this.isLoadingMore() || this.endReached()) return;

    this.isLoadingMore.set(true);

    this.galleryService.getGalleryItems({pageNumber: this.page, pageSize: this.pageSize}).subscribe({
      next: (resp: PagedResult<GalleryItem>) => {
        const incoming: GalleryItem[] = resp.items ?? [];


        this.items.set([...this.items(), ...incoming]);

        if (incoming.length === 0 || !resp.hasNextPage) {
          this.endReached.set(true);
          return;
        }

        if (incoming.length < this.pageSize) {
          this.endReached.set(true);
        } else {
          this.page += 1;
        }

      },
      error: (error) => {
        this.toastService.showError(error.toString());
      },
      complete: () => {
        this.isLoadingMore.set(false);
      }
    });
  }

  reloadLayout(): void {
    if (this.masonry) {
      this.masonry.reloadItems();
      this.masonry.layout();
    }
  }
  timeout: any;

  imageLoaded() {
    clearTimeout(this.timeout);
    this.timeout = setTimeout(() => {
      this.reloadLayout();
    }, 500);
  }
}
