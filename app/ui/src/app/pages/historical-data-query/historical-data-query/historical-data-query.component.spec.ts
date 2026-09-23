import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HistoricalDataQueryComponent } from './historical-data-query.component';

describe('HistoricalDataQueryComponent', () => {
  let component: HistoricalDataQueryComponent;
  let fixture: ComponentFixture<HistoricalDataQueryComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [HistoricalDataQueryComponent]
    });
    fixture = TestBed.createComponent(HistoricalDataQueryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
