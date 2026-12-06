import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserDisplayNameComponent } from './user-display-name.component';
import { getUserDisplayName } from './user-display-name';

describe('getUserDisplayName', () => {
  it('should return the user-name for a user without a given name and a family name', () => {
    expect(getUserDisplayName({ name: 'exampleuser' })).toBe('exampleuser');
    expect(getUserDisplayName({ name: 'exampleuser', givenName: null, familyName: null })).toBe('exampleuser');
  });

  it('should return the user-name when neither name contains a printable character', () => {
    expect(getUserDisplayName({ name: 'exampleuser', givenName: '', familyName: '  ' })).toBe('exampleuser');
    expect(getUserDisplayName({ name: 'exampleuser', givenName: '\t', familyName: '\n' })).toBe('exampleuser');
  });

  it('should return the given name, the family name and the user-name in brackets when both names are given', () => {
    expect(getUserDisplayName({ name: 'exampleuser', givenName: 'Example', familyName: 'User' })).toBe('Example User (exampleuser)');
  });

  it('should leave exactly one whitespace before the bracket when the family name is not given', () => {
    expect(getUserDisplayName({ name: 'exampleuser', givenName: 'Example', familyName: '' })).toBe('Example (exampleuser)');
    expect(getUserDisplayName({ name: 'exampleuser', givenName: 'Example', familyName: null })).toBe('Example (exampleuser)');
  });

  it('should begin with the family name without a leading whitespace when the given name is not given', () => {
    expect(getUserDisplayName({ name: 'exampleuser', givenName: ' ', familyName: 'User' })).toBe('User (exampleuser)');
    expect(getUserDisplayName({ name: 'exampleuser', familyName: 'User' })).toBe('User (exampleuser)');
  });

  it('should trim the given name and the family name', () => {
    expect(getUserDisplayName({ name: 'exampleuser', givenName: ' Example ', familyName: ' User ' })).toBe('Example User (exampleuser)');
  });

  it('should return an empty text when no user is available', () => {
    expect(getUserDisplayName(null)).toBe('');
    expect(getUserDisplayName(undefined)).toBe('');
  });
});

describe('UserDisplayNameComponent', () => {
  let component: UserDisplayNameComponent;
  let fixture: ComponentFixture<UserDisplayNameComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [
        UserDisplayNameComponent,
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(UserDisplayNameComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  it('should show the display-name of the given user', () => {
    component.user = { name: 'exampleuser', givenName: 'Example', familyName: 'User' };
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).textContent).toBe('Example User (exampleuser)');
  });

  it('should show the user-name of a user without a given name and a family name', () => {
    component.user = { name: 'exampleuser' };
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).textContent).toBe('exampleuser');
  });
});
