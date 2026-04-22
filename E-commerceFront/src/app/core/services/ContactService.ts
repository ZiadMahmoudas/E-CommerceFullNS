import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { API_URL } from '../token/token';

@Injectable({
  providedIn: 'root'
})
export class ContactService {
  constructor(private http:HttpClient){}
  private baseURL = inject(API_URL);
   Contact(data:any){
    return this.http.post(`${this.baseURL}Contact/send`,data,{withCredentials:true})
  }
}
