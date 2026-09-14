import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HistoricalDataApprovedComponent } from './historical-data-approved.component';

describe('HistoricalDataApprovedComponent', () => {
  let component: HistoricalDataApprovedComponent;
  let fixture: ComponentFixture<HistoricalDataApprovedComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [HistoricalDataApprovedComponent]
    });
    fixture = TestBed.createComponent(HistoricalDataApprovedComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
