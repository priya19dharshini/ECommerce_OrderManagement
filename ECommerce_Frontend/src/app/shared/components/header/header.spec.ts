
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Header } from './header';

describe('Header', () => {
  let component: Header;
  let fixture: ComponentFixture<Header>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Header]
    }).compileComponents();

    fixture = TestBed.createComponent(Header);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should render the header element', () => {
    const headerElement =
      fixture.nativeElement.querySelector('header');

    expect(headerElement).toBeTruthy();
  });


it('should display the app name passed through Input', () => {
  fixture.componentRef.setInput(
    'appName',
    'E-Commerce Order Management'
  );

  fixture.detectChanges();

  const heading: HTMLElement =
    fixture.nativeElement.querySelector('h1');

  expect(heading.textContent)
    .toContain('E-Commerce Order Management');
});
});
