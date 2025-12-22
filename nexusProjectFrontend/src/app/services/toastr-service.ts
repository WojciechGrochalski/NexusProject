import {
  Injectable,
  inject,
  EnvironmentInjector,
  createComponent,
  ApplicationRef,
  PLATFORM_ID,
  Inject, 

} from '@angular/core';
import { isPlatformBrowser } from '@angular/common'; 

import { ToastComponent } from '../components/toastr/toast.components';

@Injectable({
  providedIn: 'root',
})
export class ToastrService {
  private injector = inject(EnvironmentInjector);
  private appRef = inject(ApplicationRef);

  // Wstrzyknięcie PLATFORM_ID jest już poprawne
  constructor(@Inject(PLATFORM_ID) private platformId: Object) {} 

  public show(
    message: string,
    type: 'success' | 'error' | 'info' = 'info',
    duration: number = 30000
  ): void {
    
    // Zabezpieczenie kodu: Uruchomienie tylko w przeglądarce
    if (isPlatformBrowser(this.platformId)) {

      // Tworzenie komponentu
      const componentRef = createComponent(ToastComponent, {
        environmentInjector: this.injector,
      });

      this.appRef.attachView(componentRef.hostView);

      // Manipulacja DOM zabezpieczona
      document.body.appendChild(componentRef.location.nativeElement);

      componentRef.instance.message = message;
      componentRef.instance.type = type;

      // Stylizacja
      componentRef.location.nativeElement.style.position = 'fixed';
      componentRef.location.nativeElement.style.bottom = '7rem';
      componentRef.location.nativeElement.style.right = '1rem';
      componentRef.location.nativeElement.style.zIndex = '1050';
      componentRef.location.nativeElement.style.width = '20rem';

      // Upewnij się, że czas jest w milisekundach, a nie sekundach (30000 ms = 30s)
      setTimeout(() => {
        this.appRef.detachView(componentRef.hostView);
        componentRef.destroy();
      }, duration);
      
    } else {
      // Opcjonalnie: Ignoruj lub loguj ostrzeżenie, gdy kod jest uruchamiany na serwerze
      console.warn('ToastService: DOM manipulation skipped on server/during build.');
    }
  }
}