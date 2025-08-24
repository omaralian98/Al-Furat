import { Component, Input } from '@angular/core';
import { GalleryItem } from '../../models';

@Component({
  selector: 'app-gallery-item',
  standalone: false,
  templateUrl: './gallery-item.component.html',
  styleUrl: './gallery-item.component.css'
})
export class GalleryItemComponent {
  @Input() item!: GalleryItem;

  getImageUrl(item: GalleryItem): string {
    return item.galleryImage?.url || '../../../assets/images/No_Image.jpg';
  }

  getImageAlt(item: GalleryItem): string {
    return item.galleryImage?.altText || item.text || 'Gallery image';
  }
}
