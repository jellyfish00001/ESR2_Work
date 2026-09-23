import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QueryCompaseModelComponent } from './query-compase-model.component';

describe('QueryCompaseModelComponent', () => {
  let component: QueryCompaseModelComponent;
  let fixture: ComponentFixture<QueryCompaseModelComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [QueryCompaseModelComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(QueryCompaseModelComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
