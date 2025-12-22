// src/app/interceptors/error-handling.interceptor.ts

import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse,
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { ToastrService } from '../app/services/toastr-service';

@Injectable()
export class ErrorHandlingInterceptor implements HttpInterceptor {
  constructor(private toastService: ToastrService) {}

  // intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
  //   return next.handle(request).pipe(
  //     catchError((error: HttpErrorResponse) => {
  //       let errorMessage = 'Wystąpił nieznany błąd po stronie serwera.';

  //       // Sprawdzanie statusu błędu
  //       switch (error.status) {
  //         case 400: // Bad Request
  //           errorMessage = `Błąd 400: Nieprawidłowe żądanie. ${error.error?.message || ''}`;
  //           this.toastService.show(errorMessage, 'error');
  //           break;

  //         case 401: // Unauthorized
  //           errorMessage = 'Błąd 401: Brak autoryzacji. Zaloguj się ponownie.';
  //           this.toastService.show(errorMessage, 'error');
  //           // Opcjonalnie: Przekierowanie do strony logowania
  //           // this.router.navigate(['/login']);
  //           break;

  //         case 404: // Not Found
  //           errorMessage = 'Błąd 404: Żądany zasób nie został znaleziony.';
  //           this.toastService.show(errorMessage, 'error');
  //           break;

  //         case 500: // Internal Server Error
  //           errorMessage = 'Błąd 500: Wewnętrzny błąd serwera. Spróbuj później.';
  //           this.toastService.show(errorMessage, 'error');
  //           break;

  //         default:
  //           // Obsługa błędów po stronie klienta (np. brak połączenia)
  //           if (error.error instanceof ErrorEvent) {
  //             errorMessage = `Błąd sieci: ${error.error.message}`;
  //           }
  //           this.toastService.show(errorMessage, 'error');
  //           break;
  //       }

  //       console.error(error); // Logowanie pełnego błędu do konsoli dla dewelopera

  //       // Zwracamy błąd, aby kod w komponencie mógł go dalej obsłużyć, jeśli jest to konieczne
  //       return throwError(() => new Error(errorMessage));
  //     })
  //   );
  // }

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    return next.handle(request).pipe(
      catchError((resp: HttpErrorResponse) => {
        if (resp) {
          if (resp.error?.key) {
            return throwError(() => resp.error);
          }
          if (resp.error?.errors) {
            return throwError(() => resp.error);
          }

          if (resp.status >= 500) {
            this.toastService.show('Wystąpił błąd serwera. Spróbuj ponownie później.', 'error');
          }
        }
        return throwError(() => new Error(resp.error));
      })
    );
  }
}
