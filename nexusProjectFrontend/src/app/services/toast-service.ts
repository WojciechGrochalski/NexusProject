import {
  Injectable,
  inject,
  EnvironmentInjector,
  createComponent,
  ApplicationRef,
} from '@angular/core';
import { ToastComponent } from '../components/toastr/toast.components';

@Injectable({
  providedIn: 'root',
})
export class ToastService {
  private injector = inject(EnvironmentInjector);
  private appRef = inject(ApplicationRef);

  public show(
    message: string,
    type: 'success' | 'error' | 'info' = 'info',
    duration: number = 30000
  ): void {
    const componentRef = createComponent(ToastComponent, {
      environmentInjector: this.injector,
    });

    this.appRef.attachView(componentRef.hostView);

    document.body.appendChild(componentRef.location.nativeElement);

    componentRef.instance.message = message;
    componentRef.instance.type = type;

    componentRef.location.nativeElement.style.position = 'fixed';
    componentRef.location.nativeElement.style.bottom = '7rem';
    componentRef.location.nativeElement.style.right = '1rem';
    componentRef.location.nativeElement.style.zIndex = '1050';
    componentRef.location.nativeElement.style.width = '20rem';

    setTimeout(() => {
      this.appRef.detachView(componentRef.hostView);
      componentRef.destroy();
    }, duration);
  }
}
