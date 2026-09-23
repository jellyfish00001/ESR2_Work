/* tslint:disable:no-unused-variable */
import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { DebugElement } from '@angular/core';

import { SilentComponent } from './silent.component';

describe('SilentComponent', () => {
  let component: SilentComponent;
  let fixture: ComponentFixture<SilentComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SilentComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SilentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
