import { TestBed } from '@angular/core/testing';

import { OrgSchoolServe } from './org-school-serve';

describe('OrgSchoolServe', () => {
  let service: OrgSchoolServe;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OrgSchoolServe);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
