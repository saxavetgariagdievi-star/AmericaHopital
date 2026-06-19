import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Bed } from './bed';

describe('Bed', () => {
  let component: Bed;
  let fixture: ComponentFixture<Bed>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Bed],
    }).compileComponents();

    fixture = TestBed.createComponent(Bed);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
