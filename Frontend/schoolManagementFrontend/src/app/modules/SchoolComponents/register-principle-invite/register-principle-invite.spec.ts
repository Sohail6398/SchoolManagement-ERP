import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RegisterPrincipleInvite } from './register-principle-invite';

describe('RegisterPrincipleInvite', () => {
  let component: RegisterPrincipleInvite;
  let fixture: ComponentFixture<RegisterPrincipleInvite>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegisterPrincipleInvite]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RegisterPrincipleInvite);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
