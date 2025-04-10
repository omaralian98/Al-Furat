import { Component , OnInit, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-button',
  standalone: false,
  templateUrl: './button.component.html',
  styleUrl: './button.component.css'
})
export class ButtonComponent implements OnInit {
  @Input() text: string = 'No Text';
  @Input() class: string = '';
  @Output() onClick: EventEmitter<any> = new EventEmitter<any>();;

  ngOnInit(): void {
  }

  handleClick() {
    this.onClick.emit();
  }
}
