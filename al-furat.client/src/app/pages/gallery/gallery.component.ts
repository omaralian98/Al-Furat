import { Component, OnInit, signal } from '@angular/core';
import { GalleryItem } from '../../models/GalleryItem';
import { GalleryService } from '../../services/gallery.service';

@Component({
  selector: 'app-gallery',
  standalone: false,
  templateUrl: './gallery.component.html',
  styleUrl: './gallery.component.css'
})

export class GalleryComponent implements OnInit {
  items = signal<GalleryItem[]>([]);

  constructor(private galleryService: GalleryService) {
  }

  ngOnInit(): void {
    this.galleryService.getGalleryItems()
      .subscribe(galleryItems => {
        galleryItems.sort();
        this.items.set(galleryItems);
      });
  }

  compare(a: GalleryItem, b: GalleryItem): number {
    const orderA = a.displayOrder ?? Infinity;
    const orderB = b.displayOrder ?? Infinity;
    return orderA - orderB;
  }

  getGalleryImageUrl(item: GalleryItem): string {
    return item.galleryImage?.url || '../../../assets/images/No_Image.jpg';
  }

  getGalleryImageAlt(item: GalleryItem): string {
    return item.galleryImage?.altText || item.text || 'Gallery image';
  }
}
