import { Inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TokenServices {
  private accessTokenKey = 'accessToken';

  setAccessToken(token: string) {
    localStorage.setItem(this.accessTokenKey, token);
  }

  getAccessToken(): string | null {
    return localStorage.getItem(this.accessTokenKey);
  }

  clearAccessToken() {
    localStorage.removeItem(this.accessTokenKey);
  }


}
