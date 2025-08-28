import {Component, EventEmitter, HostBinding, Input, OnInit, Output, Renderer2, signal} from '@angular/core';
import {GalleryItem, Image} from '../../models';
import { faTimes, faChevronRight, faChevronLeft, faMagnifyingGlassPlus, faMagnifyingGlassMinus, faExpandAlt, faCompressAlt, faEye, faEyeSlash } from '@fortawesome/free-solid-svg-icons'

@Component({
  selector: 'app-gallery-item',
  standalone: false,
  templateUrl: './gallery-item.component.html',
  styleUrl: './gallery-item.component.css'
})
export class GalleryItemComponent {
  @Input() item!: GalleryItem;
  @Input() NoOpen = signal<boolean>(false);
  @Output() loaded: EventEmitter<any> = new EventEmitter();

  emit() {
    this.loaded?.emit();
  }

  opened: boolean = false;
  closeIcon = faTimes;
  rightArrow = faChevronRight;
  leftArrow = faChevronLeft;
  selectedImage?: Image;
  index: number = 0;
  subImages: Image[] = [];


  isTextExpanded: boolean = false;
  isImageExpanded: boolean = false;

  fullscreenIcon = faExpandAlt;
  normalIcon = faCompressAlt;
  zoomInIcon = faMagnifyingGlassPlus;
  zoomOutIcon = faMagnifyingGlassMinus;

  maxZoomLevel: number = 200;
  minZoomLevel: number = 50;
  zoomLevel: number = Math.max(this.minZoomLevel, 100);

  showUtilitiesIcon = faEye;
  hideUtilitiesIcon = faEyeSlash;

  isUtilitiesHidden: boolean = false;


  constructor(private renderer: Renderer2) { }


  open() {
    if (this.NoOpen()) {
      return;
    }
    this.subImages = this.item.subImages ?? [];
    this.selectedImage = this.item.image;
    this.opened = true;
    this.renderer.addClass(document.body, 'no-scroll');
  }

  close() {
    this.opened = false;
    this.renderer.removeClass(document.body, 'no-scroll');
  }

  select(image: Image): void {
    console.log(image);
    this.selectedImage = image;
  }

  isNullOrWhitespace(str?: string): boolean {
    return str === null || str === undefined || String(str).trim().length === 0;
  }

  next(): void {
    if (!this.item.subImages || this.subImages.length === 0) return;

    if (this.selectedImage === this.item) {
      this.index = 0;
      this.selectedImage = this.subImages[0];
    }
    else {
      this.index++;

      if (this.index >= this.subImages.length) {
        this.index = 0;
        this.selectedImage = this.item.image;
      }
      else {
        this.selectedImage = this.subImages[this.index];
      }
    }
  }

  previous(): void {
    if (!this.item.subImages || this.subImages.length === 0) return;

    if (this.selectedImage === this.item) {
      this.index = this.subImages.length - 1;
      this.selectedImage = this.subImages[this.index];
    }
    else {
      this.index--;

      if (this.index < 0) {
        this.index = 0;
        this.selectedImage = this.item.image;
      } else {
        this.selectedImage = this.subImages[this.index];
      }
    }
  }

  getImageUrl(item: GalleryItem): string {
    return item.image?.url || 'assets/images/No_Image.jpg';
  }

  getImageAlt(item: GalleryItem): string {
    return item.image?.altText || 'Gallery image';
  }

  expandText(): void {
    this.isTextExpanded = !this.isTextExpanded;
  }

  expandImage(): void {
    this.isImageExpanded = !this.isImageExpanded;
  }

  zoomIn(): void {
    this.zoomLevel = Math.min(this.zoomLevel + 10, this.maxZoomLevel);
  }

  zoomOut(): void {
    this.zoomLevel = Math.max(this.zoomLevel - 10, this.minZoomLevel);
  }

  toggleUtilitiesVisibilty(): void {
    this.isUtilitiesHidden = !this.isUtilitiesHidden;
  }

  ngOnDestroy() {
    this.renderer.removeClass(document.body, 'no-scroll');
  }
}
