import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomSelectItemComponent } from './custom-select-item.component';

describe('CustomSelectItemComponent', () => {
  let component: CustomSelectItemComponent;
  let fixture: ComponentFixture<CustomSelectItemComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [CustomSelectItemComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomSelectItemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
