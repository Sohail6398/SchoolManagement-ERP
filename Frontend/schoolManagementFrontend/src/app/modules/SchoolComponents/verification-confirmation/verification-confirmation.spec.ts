import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VerificationConfirmation } from './verification-confirmation';

describe('VerificationConfirmation', () => {
  let component: VerificationConfirmation;
  let fixture: ComponentFixture<VerificationConfirmation>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VerificationConfirmation]
    })
    .compileComponents();

    fixture = TestBed.createComponent(VerificationConfirmation);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
