import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddCompaseModelComponent } from './add-compase-model.component';

describe('AddCompaseModelComponent', () => {
  let component: AddCompaseModelComponent;
  let fixture: ComponentFixture<AddCompaseModelComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddCompaseModelComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddCompaseModelComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
