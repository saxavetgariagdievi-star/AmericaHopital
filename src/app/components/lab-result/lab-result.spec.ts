import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LabResult } from './lab-result';

describe('LabResult', () => {
  let component: LabResult;
  let fixture: ComponentFixture<LabResult>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LabResult],
    }).compileComponents();

    fixture = TestBed.createComponent(LabResult);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
