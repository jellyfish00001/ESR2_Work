import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FinancePendingReverseListComponent } from './finance-pending-reverse-list.component';

describe('FinancePendingAccountListComponent', () => {
  let component: FinancePendingReverseListComponent;
  let fixture: ComponentFixture<FinancePendingReverseListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [FinancePendingReverseListComponent]
    })
      .compileComponents();

    fixture = TestBed.createComponent(FinancePendingReverseListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
