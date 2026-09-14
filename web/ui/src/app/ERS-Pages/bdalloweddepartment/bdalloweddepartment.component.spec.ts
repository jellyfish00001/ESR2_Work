import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BdalloweddepartmentComponent } from './bdalloweddepartment.component';

describe('BdalloweddepartmentComponent', () => {
  let component: BdalloweddepartmentComponent;
  let fixture: ComponentFixture<BdalloweddepartmentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [BdalloweddepartmentComponent]
    })
      .compileComponents();

    fixture = TestBed.createComponent(BdalloweddepartmentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
