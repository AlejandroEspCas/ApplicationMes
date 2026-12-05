import { HttpInterceptorFn } from '@angular/common/http';

export const DEFAULT_USER = 'SystemAdmin';

export const userHeaderInterceptor: HttpInterceptorFn = (request, next) => {
  const requestWithUser = request.clone({
    setHeaders: {
      'X-User': DEFAULT_USER
    }
  });

  return next(requestWithUser);
};
