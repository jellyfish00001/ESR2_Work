import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RequestScheduleMaintenanceComponent } from './request-schedule-maintenance.component';

describe('RequestScheduleMaintenanceComponent', () => {
  let component: RequestScheduleMaintenanceComponent;
  let fixture: ComponentFixture<RequestScheduleMaintenanceComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [RequestScheduleMaintenanceComponent]
    });
    fixture = TestBed.createComponent(RequestScheduleMaintenanceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
