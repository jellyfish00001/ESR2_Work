import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompaseModelMaintainComponent } from './compase-model-maintain.component';

describe('CompaseModelMaintainComponent', () => {
  let component: CompaseModelMaintainComponent;
  let fixture: ComponentFixture<CompaseModelMaintainComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompaseModelMaintainComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CompaseModelMaintainComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
