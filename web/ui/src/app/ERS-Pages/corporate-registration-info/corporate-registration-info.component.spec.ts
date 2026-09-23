import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CorporateRegistrationInfoComponent } from './corporate-registration-info.component';

describe('CorporateRegistrationInfoComponent', () => {
  let component: CorporateRegistrationInfoComponent;
  let fixture: ComponentFixture<CorporateRegistrationInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [CorporateRegistrationInfoComponent]
    })
      .compileComponents();

    fixture = TestBed.createComponent(CorporateRegistrationInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
