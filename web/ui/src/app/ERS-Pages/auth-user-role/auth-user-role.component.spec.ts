import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AuthUserRoleComponent } from './auth-user-role.component';

describe('AuthUserRoleComponent', () => {
  let component: AuthUserRoleComponent;
  let fixture: ComponentFixture<AuthUserRoleComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AuthUserRoleComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AuthUserRoleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
