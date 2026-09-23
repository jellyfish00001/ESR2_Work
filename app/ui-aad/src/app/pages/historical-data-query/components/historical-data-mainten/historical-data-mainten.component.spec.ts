import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HistoricalDataMaintenComponent } from './historical-data-mainten.component';

describe('HistoricalDataMaintenComponent', () => {
  let component: HistoricalDataMaintenComponent;
  let fixture: ComponentFixture<HistoricalDataMaintenComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [HistoricalDataMaintenComponent]
    });
    fixture = TestBed.createComponent(HistoricalDataMaintenComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
