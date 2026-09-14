import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AnalysisResultQueryComponent } from './analysis-result-query.component';

describe('AnalysisResultQueryComponent', () => {
  let component: AnalysisResultQueryComponent;
  let fixture: ComponentFixture<AnalysisResultQueryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AnalysisResultQueryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AnalysisResultQueryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
