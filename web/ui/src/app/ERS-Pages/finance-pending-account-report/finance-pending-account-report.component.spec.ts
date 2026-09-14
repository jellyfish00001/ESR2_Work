import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FinancePendingAccountReportComponent } from './finance-pending-account-report.component';

describe('FinancePendingAccountReportComponent', () => {
  let component: FinancePendingAccountReportComponent;
  let fixture: ComponentFixture<FinancePendingAccountReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [FinancePendingAccountReportComponent]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FinancePendingAccountReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
