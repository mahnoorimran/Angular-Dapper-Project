import { Injectable } from '@angular/core';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class TokenTimerService {
   private timer: any;

  constructor(private authService: AuthService) { }

  startTokenTimer() {
    const expiry = this.authService.getTokenExpiration();
    if (!expiry) return;

    const now = new Date();
    const diffInMs = expiry.getTime() - now.getTime();
    const notifyTime = diffInMs - (5 * 60 * 1000); // Notify 5 minutes before expiry

    if (notifyTime > 0) {
      this.timer = setTimeout(() => {
        alert('Your session will expire in 5 minutes. Please save your work or extend the session.');
      }, notifyTime);
    }
  }

  clearTimer() {
    if (this.timer) {
      clearTimeout(this.timer);
    }
  }

 
}
