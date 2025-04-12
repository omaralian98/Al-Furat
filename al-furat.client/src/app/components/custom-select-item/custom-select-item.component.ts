import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-custom-select-item',
  standalone: false,
  templateUrl: './custom-select-item.component.html',
  styleUrl: './custom-select-item.component.css'
})
export class CustomSelectItemComponent<T> {
  @Input() image?: string;
  @Input() text: string = '';
  @Input() value?: T;
}
