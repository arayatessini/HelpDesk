import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const httpErrorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let message = 'Ocurrió un error inesperado.';

      if (error.status === 400) {
        message = 'La solicitud contiene datos inválidos.';
      }

      if (error.status === 404) {
        message = 'El recurso solicitado no fue encontrado.';
      }

      if (error.status === 500) {
        message = 'Ocurrió un error interno en el servidor.';
      }

      const customError = {
        status: error.status,
        message,
        originalError: error
      };

      return throwError(() => customError);
    })
  );
};