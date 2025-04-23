import { Component, HostBinding, Input, OnInit, Renderer2 } from '@angular/core';
import { GalleryItem } from '../../models/GalleryItem';
import { faTimes, faChevronRight, faChevronLeft, faMagnifyingGlassPlus, faMagnifyingGlassMinus, faExpandAlt, faCompressAlt, faEye, faEyeSlash } from '@fortawesome/free-solid-svg-icons'

@Component({
  selector: 'app-gallery-item',
  standalone: false,
  templateUrl: './gallery-item.component.html',
  styleUrl: './gallery-item.component.css'
})
export class GalleryItemComponent implements OnInit {
  @Input() item!: GalleryItem;
  opened: boolean = false;
  closeIcon = faTimes;
  rightArrow = faChevronRight;
  leftArrow = faChevronLeft;
  selectedImage?: GalleryItem;
  index: number = 0;
  subItems: GalleryItem[] = [];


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

  ngOnInit(): void {

  }

  open() {
    this.subItems = this.item.subItems ?? [];
    this.selectedImage = this.item;
    this.opened = true;
    this.renderer.addClass(document.body, 'no-scroll');
  }

  close() {
    this.opened = false;
    this.renderer.removeClass(document.body, 'no-scroll');
  }

  select(selectedImage: GalleryItem): void {
    this.selectedImage = selectedImage;
  }

  isNullOrWhitespace(str?: string): boolean {
    return str === null || str === undefined || String(str).trim().length === 0;
  }

  next(): void {
    if (!this.item.subItems || this.subItems.length === 0) return;

    if (this.selectedImage === this.item) {
      this.index = 0;
      this.selectedImage = this.subItems[0];
    }
    else {
      this.index++;

      if (this.index >= this.subItems.length) {
        this.index = 0;
        this.selectedImage = this.item;
      }
      else {
        this.selectedImage = this.subItems[this.index];
      }
    }
  }

  previous(): void {
    if (!this.item.subItems || this.subItems.length === 0) return;

    if (this.selectedImage === this.item) {
      this.index = this.subItems.length - 1;
      this.selectedImage = this.subItems[this.index];
    }
    else {
      this.index--;

      if (this.index < 0) {
        this.index = 0;
        this.selectedImage = this.item;
      } else {
        this.selectedImage = this.subItems[this.index];
      }
    }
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

  @HostBinding('style.grid-column') get gridColumn() {
    return `span ${this.columnSpan()}`;
  }

  @HostBinding('style.grid-row') get gridRow() {
    return `span ${this.rowSpan()}`;
  }

  columnSpan(): number {
    if (!this.item.columnsCount) return 1;
    return Math.max(1, this.item.columnsCount);
  }

  rowSpan(): number {
    if (!this.item.rowsCount) return 1;
    return Math.max(1, this.item.rowsCount);
  }

  ngOnDestroy() {
    this.renderer.removeClass(document.body, 'no-scroll');
  }
}
