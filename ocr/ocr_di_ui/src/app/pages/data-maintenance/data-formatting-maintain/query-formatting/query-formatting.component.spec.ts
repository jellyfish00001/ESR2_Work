import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QueryFormattingComponent } from './query-formatting.component';

describe('QueryFormattingComponent', () => {
  let component: QueryFormattingComponent;
  let fixture: ComponentFixture<QueryFormattingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [QueryFormattingComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(QueryFormattingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
