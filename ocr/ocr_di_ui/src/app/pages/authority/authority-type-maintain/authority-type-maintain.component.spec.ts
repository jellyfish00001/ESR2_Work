import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AuthorityTypeMaintainComponent } from './authority-type-maintain.component';

describe('AuthorityTypeMaintainComponent', () => {
  let component: AuthorityTypeMaintainComponent;
  let fixture: ComponentFixture<AuthorityTypeMaintainComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuthorityTypeMaintainComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AuthorityTypeMaintainComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
