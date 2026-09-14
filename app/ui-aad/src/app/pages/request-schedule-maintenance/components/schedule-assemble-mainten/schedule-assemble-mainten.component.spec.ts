import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ScheduleAssembleMaintenComponent } from './schedule-assemble-mainten.component';

describe('ScheduleAssembleMaintenComponent', () => {
  let component: ScheduleAssembleMaintenComponent;
  let fixture: ComponentFixture<ScheduleAssembleMaintenComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [ScheduleAssembleMaintenComponent]
    });
    fixture = TestBed.createComponent(ScheduleAssembleMaintenComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
