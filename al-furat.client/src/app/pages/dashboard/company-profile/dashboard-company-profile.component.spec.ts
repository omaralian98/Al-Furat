import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DashboardCompanyProfileComponent } from './dashboard-company-profile.component';

describe('DashboardCompanyProfileComponent', () => {
  let component: DashboardCompanyProfileComponent;
  let fixture: ComponentFixture<DashboardCompanyProfileComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DashboardCompanyProfileComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DashboardCompanyProfileComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
