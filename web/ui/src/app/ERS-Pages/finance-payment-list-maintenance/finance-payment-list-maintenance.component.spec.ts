import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FinancePaymentListMaintenanceComponent } from './finance-payment-list-maintenance.component';

describe('Py002Component', () => {
  let component: FinancePaymentListMaintenanceComponent;
  let fixture: ComponentFixture<FinancePaymentListMaintenanceComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [FinancePaymentListMaintenanceComponent]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FinancePaymentListMaintenanceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
