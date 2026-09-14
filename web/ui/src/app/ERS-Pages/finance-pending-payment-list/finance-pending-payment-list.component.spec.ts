import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FinancePendingPaymentListComponent } from './finance-pending-payment-list.component';

describe('FinancePendingPaymentListComponent', () => {
  let component: FinancePendingPaymentListComponent;
  let fixture: ComponentFixture<FinancePendingPaymentListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [FinancePendingPaymentListComponent]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FinancePendingPaymentListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
