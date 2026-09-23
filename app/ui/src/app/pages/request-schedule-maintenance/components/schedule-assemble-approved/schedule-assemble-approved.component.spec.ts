import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ScheduleAssembleApprovedComponent } from './schedule-assemble-approved.component';

describe('ScheduleAssembleApprovedComponent', () => {
  let component: ScheduleAssembleApprovedComponent;
  let fixture: ComponentFixture<ScheduleAssembleApprovedComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [ScheduleAssembleApprovedComponent]
    });
    fixture = TestBed.createComponent(ScheduleAssembleApprovedComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
