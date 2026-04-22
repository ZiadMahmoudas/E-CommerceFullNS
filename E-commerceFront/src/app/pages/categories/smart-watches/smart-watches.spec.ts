import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SmartWatches } from './smart-watches';

describe('SmartWatches', () => {
  let component: SmartWatches;
  let fixture: ComponentFixture<SmartWatches>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SmartWatches]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SmartWatches);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
