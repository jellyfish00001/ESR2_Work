import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddResultCompaseModelComponent } from './add-result-compase-model.component';

describe('AddResultCompaseModelComponent', () => {
  let component: AddResultCompaseModelComponent;
  let fixture: ComponentFixture<AddResultCompaseModelComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddResultCompaseModelComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddResultCompaseModelComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
