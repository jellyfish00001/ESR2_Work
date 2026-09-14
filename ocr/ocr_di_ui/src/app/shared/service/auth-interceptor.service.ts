import { HttpClient, HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { ConfigService } from './config.service'; // Adjust the path as necessary
import { JwtHelperService } from '@auth0/angular-jwt';

@Injectable({
  providedIn: 'root'
})
export class AuthInterceptorService implements HttpInterceptor {
  portalUrl: any;
  configList: any;
  constructor(private router: Router, private jwtHelper: JwtHelperService, private httpClient: HttpClient, private ConfigService: ConfigService) {
   // console.log('AuthInterceptorService initialized');
   }

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const idToken = localStorage.getItem("idToken");
    const mockUserId = localStorage.getItem("MockUserId");
    const configStr = sessionStorage.getItem('config');
    this.configList = configStr ? JSON.parse(configStr) : {};
    this.portalUrl = this.configList?.portal?.loginUrl || '/';
    if (this.isFileUploadRequest(req)) {
      return next.handle(req);
    }

    if (idToken === 'undefined' || (idToken && this.jwtHelper.isTokenExpired(idToken))) {
      // Token expired, handle the error
      this.handleAuthError();
      return throwError('Token expired');
    }

    let headers = req.headers;
    if (idToken && !this.jwtHelper.isTokenExpired(idToken)) {
      headers = headers.set("Authorization", "Bearer " + idToken);
    }
    if (mockUserId) {
      headers = headers.set("MockUserId", mockUserId);
    }
    const modifiedReq = req.clone({ headers });

    return next.handle(modifiedReq).pipe(
      catchError((error) => {
        if (error instanceof HttpErrorResponse && (error.status === 601 || error.status === 602 || error.status === 603)) {
          // Token expired or unauthorized
          this.handleAuthError();
        }
        return throwError(error);
      })
    );
  }
  private isFileUploadRequest(req: HttpRequest<any>): any {

    const contentType = req.headers.get('Content-Type');
    const url = req.url;
    return (contentType && contentType.startsWith('multipart/form-data')) ||
      url.includes('/upload') ||
      url.includes('/files');
  }

  private handleAuthError() {
    console.log('Token expired or unauthorized, redirect to login page');
    // Clear token and user information from localStorage or sessionStorage
    localStorage.removeItem('idToken');
    localStorage.removeItem('userEmpno');
    localStorage.removeItem('userName');
    window.location.href = this.portalUrl;
  }
}
