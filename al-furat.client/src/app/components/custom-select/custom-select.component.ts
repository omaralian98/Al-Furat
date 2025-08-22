import { Component, ContentChildren, QueryList, AfterContentInit, Output, EventEmitter, Input } from '@angular/core';
import { CustomSelectItemComponent } from '../custom-select-item/custom-select-item.component';
import {IconDefinition} from '@fortawesome/free-brands-svg-icons';

@Component({
  selector: 'app-custom-select',
  standalone: false,
  templateUrl: './custom-select.component.html',
  styleUrl: './custom-select.component.css'
})
export class CustomSelectComponent<T> implements AfterContentInit {
  @ContentChildren(CustomSelectItemComponent) items!: QueryList<CustomSelectItemComponent<T>>;
  @Output() onSelect: EventEmitter<T> = new EventEmitter<T>();
  @Input() selected?: T;
  @Input() icon?: IconDefinition;

  dropdownOpen = false;
  selectedItem?: CustomSelectItemComponent<T>;

  ngAfterContentInit(): void {
    if (this.items && this.items.length > 0) {
      var item = this.items.find(x => x.value == this.selected);
      if (!item) {
        item = this.items.first;
      }

      this.selectItem(item);
    }
  }

  toggleDropdown(): void {
    this.dropdownOpen = !this.dropdownOpen;
  }

  selectItem(item: CustomSelectItemComponent<T>): void {
    this.selectedItem = item;
    this.dropdownOpen = false;
    this.onSelect?.emit(item.value);
  }
}
