
import { TestBed } from '@angular/core/testing';
import { Router, UrlTree } from '@angular/router';
import { authGuard } from './auth-guard';
import { TokenService } from '../services/token.service';
import { describe, it, expect, beforeEach, vi } from 'vitest';

describe('authGuard', () => {
  let tokenServiceMock: {
    hasToken: ReturnType<typeof vi.fn>;
  };

  let router: Router;

  beforeEach(() => {
    tokenServiceMock = {
      hasToken: vi.fn()
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: TokenService, useValue: tokenServiceMock },
        {
          provide: Router,
          useValue: {
            createUrlTree: vi.fn().mockReturnValue({ redirect: '/login' })
          }
        }
      ]
    });

    router = TestBed.inject(Router);
  });

  it('should allow an authenticated user', () => {
    tokenServiceMock.hasToken.mockReturnValue(true);

    const result = TestBed.runInInjectionContext(() => authGuard({} as any, {} as any));

    expect(result).toBe(true);
    expect(tokenServiceMock.hasToken).toHaveBeenCalled();
  });

  it('should redirect an unauthenticated user to login', () => {
    tokenServiceMock.hasToken.mockReturnValue(false);

    const result = TestBed.runInInjectionContext(() => authGuard({} as any, {} as any));

    expect(tokenServiceMock.hasToken).toHaveBeenCalled();
    expect(router.createUrlTree).toHaveBeenCalledWith(['/login']);
    expect(result).toEqual({ redirect: '/login' });
  });
});
