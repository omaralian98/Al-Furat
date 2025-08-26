import {Component, OnInit, signal, ViewChild} from '@angular/core';
import {GalleryItem} from '../../models';
import {GalleryService, ToastService} from '../../services';
import {NgxMasonryComponent, NgxMasonryOptions} from 'ngx-masonry';
import {of} from 'rxjs';
import {catchError, tap} from 'rxjs/operators';
import {PagedResult} from '../../models/PagedResult';
import {AfterViewInit, OnDestroy} from '@angular/core';

@Component({
  selector: 'app-gallery',
  standalone: false,
  templateUrl: './gallery.component.html',
  styleUrl: './gallery.component.css'
})
export class GalleryComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild(NgxMasonryComponent) masonry!: NgxMasonryComponent;

  items = signal<GalleryItem[]>([]);
  isLoading = signal<boolean>(true);

  masonryOptions: NgxMasonryOptions | undefined;

  page = 1;
  readonly pageSize = 20;
  isLoadingMore = signal<boolean>(false);
  endReached = signal<boolean>(false);

  @ViewChild('infiniteScrollAnchor', {static: false}) infiniteScrollAnchor: any;
  private io?: IntersectionObserver;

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

  ngAfterViewInit(): void {
    this.setupIntersectionObserver();
  }

  ngOnDestroy(): void {
    if (this.io) {
      this.io.disconnect();
      this.io = undefined;
    }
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

        setTimeout(() => this.reloadLayout(), 250);
      },
      error: (error) => {
        this.toastService.showError(error.toString());
      },
      complete: () => {
        this.isLoadingMore.set(false);
      }
    });
  }

  private setupIntersectionObserver(): void {
    if (this.io) {
      this.io.disconnect();
    }
    if (!this.infiniteScrollAnchor?.nativeElement) return;

    this.io = new IntersectionObserver((entries) => {
      const entry = entries[0];
      if (entry.isIntersecting) {
        this.loadNextPage();
      }
    }, {
      root: null,
      rootMargin: '800px 0px',
      threshold: 0.01
    });

    this.io.observe(this.infiniteScrollAnchor.nativeElement);
  }

  reloadLayout(): void {
    if (this.masonry) {
      this.masonry.reloadItems();
      this.masonry.layout();
    }
  }

  isReloaded: boolean = false;

  loaded(): void {
    if (!this.isReloaded) {
      setTimeout(() => {
        this.reloadLayout();
        if (!this.io) {
          this.setupIntersectionObserver();
        }
      }, 500);
      this.isReloaded = true;
    }
  }
}
