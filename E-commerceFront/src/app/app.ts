import { ChangeDetectorRef, Component, NgZone } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Navbar } from "./layout/navbar/navbar";
import { Footer } from "./layout/footer/footer";
import { Auth } from './core/services/auth';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Navbar, Footer],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected title = 'E-commerceFront';
  constructor(private auth:Auth,private ngZone:NgZone,private cdr:ChangeDetectorRef){}
  ngOnInit(){
           setTimeout(() => {
        this.cdr.detectChanges();
    });
        this.scheduleTokenRefresh();
  }
  private refreshInterval: any;


  ngOnDestroy() {
    if (this.refreshInterval) {
      clearInterval(this.refreshInterval);
    }
  }

  scheduleTokenRefresh(): void {
    // Check token every 30 seconds instead of 5 seconds (better performance)
    this.refreshInterval = setInterval(() => {
      const token = this.auth.getAccessToken();
      
      if (!token) {
        return; // No token, skip
      }

      try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        const expiry = payload.exp;
        const now = Math.floor(Date.now() / 1000);
        const secondsLeft = expiry - now;

        // Refresh token 2 minutes before expiry (120 seconds)
        if (secondsLeft > 0 && secondsLeft <= 120) {
          console.log(`⏰ Token expiring in ${secondsLeft}s, refreshing...`);
          
          this.auth.refreshToken().subscribe({
            next: (data) => {
              console.log('✅ Token refreshed successfully');
              this.ngZone.run(() => {
                this.cdr.detectChanges();
              });
            },
            error: (err) => {
              console.error('❌ Failed to refresh token:', err);
              
              // If refresh fails, logout user
              this.auth.removeAccessToken();
              window.location.href = '/login';
            }
          });
        }
      } catch (error) {
        console.error('❌ Error parsing token:', error);
        this.auth.removeAccessToken();
      }
    }, 30000); // Check every 30 seconds
  }
}
