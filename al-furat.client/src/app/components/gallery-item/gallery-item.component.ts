import {Component, EventEmitter, Input, OnInit, Output} from '@angular/core';
import { GalleryItem } from '../../models';

@Component({
  selector: 'app-gallery-item',
  standalone: false,
  templateUrl: './gallery-item.component.html',
  styleUrl: './gallery-item.component.css'
})
export class GalleryItemComponent {
  @Input() item!: GalleryItem;
  @Output() loaded: EventEmitter<any> = new EventEmitter();


  getImageUrl(item: GalleryItem): string {
    return item.galleryImage?.url || 'assets/images/No_Image.jpg';
  }

  getImageAlt(item: GalleryItem): string {
    return item.galleryImage?.altText || item.text || 'Gallery image';
  }

  emit() {
    this.loaded?.emit();
  }
}
