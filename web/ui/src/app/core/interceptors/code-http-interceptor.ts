
import { Injectable } from '@angular/core';
import { EMPTY, Observable, throwError } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
import {
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
  HttpErrorResponse,
} from '@angular/common/http';
import { Router } from '@angular/router';
import { MsalService } from '@azure/msal-angular';

@Injectable()
export class CodeHttpInterceptor implements HttpInterceptor {
  constructor(private router: Router) { }
  intercept(
    req: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {
    // 获取 MockUserId
    const mockUserId = localStorage.getItem('MockUserId');
    let clonedReq = req;
    if (mockUserId) {
      clonedReq = req.clone({
        setHeaders: {
          MockUserId: mockUserId
        }
      });
    }
    return next.handle(clonedReq).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.redirectToLogin(); // 重定向到登录页面
          return EMPTY; // 返回空 Observable
        }
        return throwError(() => error);
      })
    );
  }




  private redirectToLogin(): void {
    localStorage.clear();
    this.router.navigate(['/login']);
  }
}
