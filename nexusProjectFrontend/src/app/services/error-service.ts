import { Injectable } from '@angular/core';
import { ToastrService } from './toastr-service';

@Injectable({
  providedIn: 'root',
})
export class ErrorService {
  constructor(private toastr: ToastrService) {}

  handleError(e: any): void {
    if (e.errors !== undefined) {
      try {
        const errorlist = Object.values(e.errors);

        errorlist.forEach((error: any) => {
          if (error.length > 0) {
            error.forEach((value: any) => {
              this.toastr.show(`${value}`, 'error');
            });
          }
        });
      } catch (e) {
        this.toastr.show('An error occurred during this action.', 'error');
      }
    } else {
      this.toastr.show('An error occurred during this action.', 'error');
    }
  }
}
