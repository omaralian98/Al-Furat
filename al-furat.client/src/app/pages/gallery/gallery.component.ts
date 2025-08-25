import { Component, OnInit, signal, ViewChild } from '@angular/core';
import { GalleryItem } from '../../models';
import {GalleryService, ToastService} from '../../services';
import { NgxMasonryComponent, NgxMasonryOptions } from 'ngx-masonry';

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

  constructor(private galleryService: GalleryService, private toastService: ToastService) {}

  ngOnInit(): void {
    this.loadGallery();
    this.galleryService.getGalleryConfiguration().subscribe({
      next: (config) => {
        this.masonryOptions = config;
      },
      complete: () => {
        this.isLoading.set(false);
      }
    });
  }

  loadGallery(): void {
    this.galleryService.getGalleryItems().subscribe({
      next: (items) => {
        const sortedItems = items.sort((a, b) => {
          const orderA = a.displayOrder ?? Infinity;
          const orderB = b.displayOrder ?? Infinity;
          return orderA - orderB;
        });

        this.items.set(sortedItems);
      },
      error: (error) => {
        this.toastService.showError(error.toString());
      }
    });
  }

  reloadLayout(): void {
    if (this.masonry) {
      this.masonry.reloadItems();
      this.masonry.layout();
    }
  }
  isReloaded: boolean = false;
  loaded(): void {
    if(!this.isReloaded) {
      setTimeout(() => {
        this.reloadLayout();
      }, 500);
      this.isReloaded = true;
    }
  }
}
