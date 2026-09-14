import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FinancePaymentListReportComponent } from './finance-payment-list-report.component';

describe('FinancePaymentListReportComponent', () => {
  let component: FinancePaymentListReportComponent;
  let fixture: ComponentFixture<FinancePaymentListReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [FinancePaymentListReportComponent]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FinancePaymentListReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
