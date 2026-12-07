import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrganisationLayout } from './organisation-layout';

describe('OrganisationLayout', () => {
  let component: OrganisationLayout;
  let fixture: ComponentFixture<OrganisationLayout>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrganisationLayout]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OrganisationLayout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
