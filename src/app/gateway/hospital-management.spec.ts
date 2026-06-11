import { TestBed } from '@angular/core/testing';

import { HospitalManagement } from './hospital-management';

describe('HospitalManagement', () => {
  let service: HospitalManagement;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(HospitalManagement);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
