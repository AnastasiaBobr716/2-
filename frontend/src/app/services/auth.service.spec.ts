import { TestBed, fakeAsync, flushMicrotasks } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { AuthService } from './auth.service';
import { IUser, UserRole } from '../models/user.model';

describe('AuthService', () => {
  const user: IUser = {
    id: 7,
    firstName: 'Анна',
    lastName: 'Иванова',
    email: 'anna@example.test',
    role: UserRole.User,
    createdAt: new Date(),
    isActive: true
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('sets current user and login state after successful login', fakeAsync(() => {
    const service = TestBed.inject(AuthService);
    const http = TestBed.inject(HttpTestingController);
    flushMicrotasks();
    http.expectOne('http://localhost:5000/api/auth/me')
      .flush({ success: false }, { status: 401, statusText: 'Unauthorized' });

    service.login(user.email, 'test-password').subscribe();
    const request = http.expectOne('http://localhost:5000/api/auth/login');
    expect(request.request.method).toBe('POST');
    expect(request.request.withCredentials).toBeTrue();
    expect(request.request.body).toEqual({
      email: user.email,
      password: 'test-password'
    });

    request.flush({ success: true, data: user });
    expect(service.isLoggedIn()).toBeTrue();
    expect(service.currentUser()).toEqual(user);
    expect(service.role()).toBe(UserRole.User);
  }));

  it('clears current user after logout', fakeAsync(() => {
    const service = TestBed.inject(AuthService);
    const http = TestBed.inject(HttpTestingController);
    flushMicrotasks();
    http.expectOne('http://localhost:5000/api/auth/me')
      .flush({ success: false }, { status: 401, statusText: 'Unauthorized' });

    service.currentUser.set(user);
    service.isLoggedIn.set(true);
    service.logout().subscribe();

    const request = http.expectOne('http://localhost:5000/api/auth/logout');
    expect(request.request.method).toBe('POST');
    expect(request.request.withCredentials).toBeTrue();
    request.flush({ success: true, data: true });

    expect(service.currentUser()).toBeNull();
    expect(service.isLoggedIn()).toBeFalse();
  }));

  it('resets authentication state when session refresh fails', fakeAsync(() => {
    const service = TestBed.inject(AuthService);
    const http = TestBed.inject(HttpTestingController);
    flushMicrotasks();
    http.expectOne('http://localhost:5000/api/auth/me')
      .flush({ message: 'Unauthorized' }, {
        status: 401,
        statusText: 'Unauthorized'
      });

    expect(service.currentUser()).toBeNull();
    expect(service.isLoggedIn()).toBeFalse();
  }));
});
