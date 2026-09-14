import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditFormattingComponent } from './edit-formatting.component';

describe('EditFormattingComponent', () => {
  let component: EditFormattingComponent;
  let fixture: ComponentFixture<EditFormattingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditFormattingComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EditFormattingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
