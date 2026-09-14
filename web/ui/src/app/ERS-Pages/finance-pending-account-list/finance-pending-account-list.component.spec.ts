import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FinancePendingAccountListComponent } from './finance-pending-account-list.component';

describe('FinancePendingAccountListComponent', () => {
  let component: FinancePendingAccountListComponent;
  let fixture: ComponentFixture<FinancePendingAccountListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [FinancePendingAccountListComponent]
    })
      .compileComponents();

    fixture = TestBed.createComponent(FinancePendingAccountListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
