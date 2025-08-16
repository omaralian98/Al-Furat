import { Component, OnInit } from '@angular/core';
import { GalleryItem } from '../../models/GalleryItem';
import { Image } from '../../models/Image';
@Component({
  selector: 'app-gallery',
  standalone: false,
  templateUrl: './gallery.component.html',
  styleUrl: './gallery.component.css'
})
export class GalleryComponent implements OnInit {
  items: GalleryItem[] = [];

  ngOnInit(): void {

    this.items.sort(this.compare);
  }

  compare(a: GalleryItem, b: GalleryItem): number {
    const orderA = a.displayOrder ?? Infinity;
    const orderB = b.displayOrder ?? Infinity;
    return orderA - orderB;
  }

  getGalleryImageUrl(item: GalleryItem): string {
    return item.galleryImage?.url || '../../../assets/images/gallery/default-gallery-image.jpg';
  }

  getGalleryImageAlt(item: GalleryItem): string {
    return item.galleryImage?.altText || item.text || 'Gallery image';
  }
}
