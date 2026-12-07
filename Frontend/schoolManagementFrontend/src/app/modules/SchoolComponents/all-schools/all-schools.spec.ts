import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AllSchools } from './all-schools';

describe('AllSchools', () => {
  let component: AllSchools;
  let fixture: ComponentFixture<AllSchools>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AllSchools]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AllSchools);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
