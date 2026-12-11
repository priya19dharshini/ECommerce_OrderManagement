
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { roleGuard } from './role-guard';
import { TokenService } from '../services/token.service';
import { describe, it, expect, beforeEach, vi } from 'vitest';

describe('roleGuard', () => {
  let tokenServiceMock: {
    getRole: ReturnType<typeof vi.fn>;
  };

  let routerMock: {
    createUrlTree: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    tokenServiceMock = {
      getRole: vi.fn()
    };

    routerMock = {
      createUrlTree: vi.fn().mockImplementation((commands) => ({
        redirect: commands
      }))
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: TokenService, useValue: tokenServiceMock },
        { provide: Router, useValue: routerMock }
      ]
    });
  });

  it('should allow an Admin to access Admin routes', () => {
    tokenServiceMock.getRole.mockReturnValue('Admin');

    const route = { data: { role: 'Admin' } } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(result).toBe(true);
    expect(tokenServiceMock.getRole).toHaveBeenCalled();
  });

  it('should redirect a Customer to Products', () => {
    tokenServiceMock.getRole.mockReturnValue('Customer');

    const route = { data: { role: 'Admin' } } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(routerMock.createUrlTree).toHaveBeenCalledWith(['/products']);
    expect(result).toEqual({ redirect: ['/products'] });
  });

  it('should redirect a user without a role to Login', () => {
    tokenServiceMock.getRole.mockReturnValue(null);

    const route = { data: { role: 'Admin' } } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(routerMock.createUrlTree).toHaveBeenCalledWith(['/login']);
    expect(result).toEqual({ redirect: ['/login'] });
  });
});
