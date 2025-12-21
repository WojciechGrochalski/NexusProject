import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div
      class="toast-container"
      [ngClass]="{
        'toast-success': type === 'success',
        'toast-error': type === 'error',
        'toast-info': type === 'info'
      }"
    >
      <h5>{{ message }}</h5>
    </div>
  `,
  styleUrls: ['./toast.components.scss'],
})
export class ToastComponent {
  @Input() message: string = '';
  @Input() type: 'success' | 'error' | 'info' = 'info';
}
