import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DataFormattingMaintainComponent } from './data-formatting-maintain.component';

describe('DataFormattingMaintainComponent', () => {
  let component: DataFormattingMaintainComponent;
  let fixture: ComponentFixture<DataFormattingMaintainComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DataFormattingMaintainComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DataFormattingMaintainComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
