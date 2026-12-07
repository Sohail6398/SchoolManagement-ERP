import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PrincipleDashboard } from './principle-dashboard';

describe('PrincipleDashboard', () => {
  let component: PrincipleDashboard;
  let fixture: ComponentFixture<PrincipleDashboard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PrincipleDashboard]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PrincipleDashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
