import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AnalysisResultReportComponent } from './analysis-result-report.component';

describe('AnalysisResultReportComponent', () => {
  let component: AnalysisResultReportComponent;
  let fixture: ComponentFixture<AnalysisResultReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AnalysisResultReportComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AnalysisResultReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
