// import { Injectable } from '@angular/core';
// import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
// import { Observable, from } from 'rxjs';
// import { switchMap } from 'rxjs/operators';
// import { AADInitService } from '../../service/sharedDataService/aad-init.service';

// @Injectable()
// export class AuthInterceptor implements HttpInterceptor {
//   constructor(private aadInit: AADInitService) {}

//   intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
//     // 只拦截API请求（可根据实际情况调整）
//     if (!req.url.startsWith('http')) {
//       return next.handle(req);
//     }
//     return from(this.aadInit.getAccessToken()).pipe(
//       switchMap(token => {
//         if (token) {
//           const authReq = req.clone({
//             setHeaders: { Authorization: `Bearer ${token}` }
//           });
//           return next.handle(authReq);
//         }
//         return next.handle(req);
//       })
//     );
//   }
// }
