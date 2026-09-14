import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddFormattingComponent } from './add-formatting.component';

describe('AddFormattingComponent', () => {
  let component: AddFormattingComponent;
  let fixture: ComponentFixture<AddFormattingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddFormattingComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddFormattingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
