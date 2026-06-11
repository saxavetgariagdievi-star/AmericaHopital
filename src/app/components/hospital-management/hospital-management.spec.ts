import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HospitalManagement } from './hospital-management';

describe('HospitalManagement', () => {
  let component: HospitalManagement;
  let fixture: ComponentFixture<HospitalManagement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HospitalManagement],
    }).compileComponents();

    fixture = TestBed.createComponent(HospitalManagement);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
