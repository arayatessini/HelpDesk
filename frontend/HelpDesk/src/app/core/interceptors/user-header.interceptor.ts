import { HttpInterceptorFn } from '@angular/common/http';

const TEST_USER_ID = '11111111-1111-1111-1111-111111111111';

export const userHeaderInterceptor: HttpInterceptorFn = (req, next) => {
  const clonedRequest = req.clone({
    setHeaders: {
      'X-User': TEST_USER_ID
    }
  });

  return next(clonedRequest);
};