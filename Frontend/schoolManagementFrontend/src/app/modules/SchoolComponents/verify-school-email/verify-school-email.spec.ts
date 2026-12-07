import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VerifySchoolEmail } from './verify-school-email';

describe('VerifySchoolEmail', () => {
  let component: VerifySchoolEmail;
  let fixture: ComponentFixture<VerifySchoolEmail>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VerifySchoolEmail]
    })
    .compileComponents();

    fixture = TestBed.createComponent(VerifySchoolEmail);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
