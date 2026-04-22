import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Headphones } from './headphones';

describe('Headphones', () => {
  let component: Headphones;
  let fixture: ComponentFixture<Headphones>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Headphones]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Headphones);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
