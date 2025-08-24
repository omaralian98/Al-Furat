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

  public masonryOptions: NgxMasonryOptions = {
    gutter: 3,
    percentPosition: false,
    columnWidth: 270,
    fitWidth: true,
    horizontalOrder: true
  };

  constructor(private galleryService: GalleryService, private toastService: ToastService) {}

  ngOnInit(): void {
    this.loadGallery();
  }

  loadGallery(): void {
    this.isLoading.set(true);
    this.galleryService.getGalleryItems().subscribe({
      next: (items) => {
        const sortedItems = items.sort((a, b) => {
          const orderA = a.displayOrder ?? Infinity;
          const orderB = b.displayOrder ?? Infinity;
          return orderA - orderB;
        });

        this.items.set(sortedItems);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.toastService.showError(error.toString());
        this.isLoading.set(false);
      }
    });
  }

  reloadLayout(): void {
    if (this.masonry) {
      this.masonry.reloadItems();
      this.masonry.layout();
    }
  }
}
