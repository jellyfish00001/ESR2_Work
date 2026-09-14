import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClientidMaintainComponent } from './clientid-maintain.component';

describe('ClientidMaintainComponent', () => {
  let component: ClientidMaintainComponent;
  let fixture: ComponentFixture<ClientidMaintainComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClientidMaintainComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ClientidMaintainComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
