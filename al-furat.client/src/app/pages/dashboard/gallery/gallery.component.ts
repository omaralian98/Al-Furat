import { Component, OnInit } from '@angular/core';
import { GalleryService } from '../../../services';
import { GalleryItem } from '../../../models';

@Component({
  selector: 'app-gallery',
  templateUrl: './gallery.component.html',
  styleUrls: ['./gallery.component.css', '../dashboard.component.css'],
  standalone: false
})
export class GalleryComponent implements OnInit {
  galleryItems: GalleryItem[] = [];
  isLoading = true;
  showAddForm = false;
  editingItem: GalleryItem | null = null;

  newItem: Partial<GalleryItem> = {
    text: '',
    columnsCount: 1,
    rowsCount: 1,
    displayOrder: 0
  };

  constructor(private galleryService: GalleryService) {}

  ngOnInit(): void {
    this.loadGalleryItems();
  }

  loadGalleryItems(): void {
    this.isLoading = true;
    this.galleryService.getGalleryItems().subscribe({
      next: (items) => {
        this.galleryItems = items.items;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading gallery items:', error);
        this.isLoading = false;
      }
    });
  }

  showAddItemForm(): void {
    this.showAddForm = true;
    this.editingItem = null;
    this.resetForm();
  }

  showEditItemForm(item: GalleryItem): void {
    this.editingItem = { ...item };
    this.newItem = { ...item };
    this.showAddForm = true;
  }

  cancelForm(): void {
    this.showAddForm = false;
    this.editingItem = null;
    this.resetForm();
  }

  saveItem(): void {
    if (this.editingItem) {
      this.updateItem();
    } else {
      this.createItem();
    }
  }

  createItem(): void {
    const item = this.newItem as GalleryItem;
    this.galleryService.createGalleryItem(item).subscribe({
      next: (createdItem) => {
        this.galleryItems.push(createdItem);
        this.showAddForm = false;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error creating gallery item:', error);
      }
    });
  }

  updateItem(): void {
    if (!this.editingItem) return;

    const item = { ...this.editingItem, ...this.newItem };
    this.galleryService.updateGalleryItem(item).subscribe({
      next: (updatedItem) => {
        const index = this.galleryItems.findIndex(i => i.id === updatedItem.id);
        if (index !== -1) {
          this.galleryItems[index] = updatedItem;
        }
        this.showAddForm = false;
        this.editingItem = null;
        this.resetForm();
      },
      error: (error) => {
        console.error('Error updating gallery item:', error);
      }
    });
  }

  deleteItem(itemId: number): void {
    if (confirm('Are you sure you want to delete this gallery item?')) {
      this.galleryService.deleteGalleryItem(itemId).subscribe({
        next: () => {
          this.galleryItems = this.galleryItems.filter(i => i.id !== itemId);
        },
        error: (error) => {
          console.error('Error deleting gallery item:', error);
        }
      });
    }
  }

  private resetForm(): void {
    this.newItem = {
      text: '',
      columnsCount: 1,
      rowsCount: 1,
      displayOrder: 0
    };
  }
}
