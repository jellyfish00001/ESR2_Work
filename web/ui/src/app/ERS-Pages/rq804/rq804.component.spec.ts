import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RQ804Component } from './rq804.component';

describe('RQ804Component', () => {
  let component: RQ804Component;
  let fixture: ComponentFixture<RQ804Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [RQ804Component]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(RQ804Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
