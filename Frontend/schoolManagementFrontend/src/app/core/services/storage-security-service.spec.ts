import { TestBed } from '@angular/core/testing';

import { StorageSecurityService } from './storage-security-service';

describe('StorageSecurityService', () => {
  let service: StorageSecurityService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StorageSecurityService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
