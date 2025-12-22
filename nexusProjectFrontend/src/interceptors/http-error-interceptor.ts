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
            this.toastService.show('A server error occurred. Please try again later.', 'error');
          }
        }
        return throwError(() => new Error(resp.error));
      })
    );
  }
}
