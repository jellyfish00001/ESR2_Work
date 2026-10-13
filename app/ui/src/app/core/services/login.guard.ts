// // import { Injectable } from '@angular/core';
// // import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router } from '@angular/router';
// // import { AuthService } from '../services/auth.service';

// // @Injectable({
// //   providedIn: 'root'
// // })
// // export class LoginGuard implements CanActivate {

// //   constructor(private authService: AuthService, private router: Router) {}

// //   canActivate(
// //     next: ActivatedRouteSnapshot,
// //     state: RouterStateSnapshot): boolean {
// //     if (this.authService.isLoggedIn()) {
// //       return true;
// //     } else {
// //       this.router.navigate(['/login']);
// //       return false;
// //     }
// //   }
// // }

// import { Injectable } from '@angular/core';
// import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, UrlTree } from '@angular/router';
// import { HttpClient } from '@angular/common/http';
// import { Router } from '@angular/router';
// import { Observable } from 'rxjs';
// import { ConfigLoaderService } from '../utils/config-loader/config-loader-service';
// import { CryptoService } from '../service/sharedDataService/crypto.service';
// import { jwtDecode } from 'jwt-decode';
// class UserToken {}
// class Permissions {
//   canActivate(): boolean {
//     return true;
//   }
// }
// @Injectable({
//   providedIn: 'root',
// })
// export class LoginGuard implements CanActivate {
//   private portalUrl!: string;
//   private idToken: string = '';
//   private searchParams: any = {};

//   private mcpApi!: string;
//   constructor(
//     private router: Router,
//     private http: HttpClient,
//     private cryptoService: CryptoService,
//     private configService: ConfigLoaderService,
//   ) {
//     this.mcpApi = this.configService.getConfig().mcpApi;
//   }
//   async canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): Promise<boolean | UrlTree> {
//     // 使用正则表达shi式匹配url中的token
//     const tokenParamMatch = state.url.match(/(mcpToken|idToken|id_token|token)=([^&]*)/);
//     let curl = state.url.split("?")[0];
//     this.searchParams = { ...state.root.queryParams };
//     // debugger;
//     console.log('tokenParams', tokenParamMatch);
//    return this.checkLogin();
//   }

//   // 判断token是否过期
//   isTokenExpired(token: string): boolean {
//     const userDate = jwtDecode(token).exp;
//     const currentTimestamp = Math.floor(Date.now() / 1000); // 当前时间戳（秒）
//     return !!Number(userDate) && Number(userDate) < currentTimestamp;
//   }


//   // 移动端处理mcpToken
//   async handleMcpToken(token: string, url?: string): Promise<boolean> {
//     try {
//       const response = await this.http.get<any>(this.configService.getConfig().mcpApi + `/api/Portal/GetUserId`,
//         {
//           headers: {
//             'Token': token,
//             'lang': '2'
//           }
//         }).toPromise();
//       const { uid, englishName } = response.data;
//       localStorage.setItem('userEmpno', uid);
//       localStorage.setItem('userName', englishName);
//       localStorage.setItem('rtnMsg', JSON.stringify(response.data));
//       const emplid = response.data.uid;
//       const newToken = await this.generateNewToken(emplid);
//       localStorage.setItem('idToken', newToken);
//       sessionStorage.setItem('idToken', newToken);
//       return this.checkLogin();
//     } catch (error) {
//       return false;
//     }
//   }
//   // 生成新的token
//   async generateNewToken(payload: any): Promise<string> {
//     return this.cryptoService.encodeToken(payload);
//   }
//   // 检查是否登录
//   checkLogin() {
//     const userEmpno = localStorage.getItem('userEmpno');
//     if (userEmpno) {
//       return true;
//     } else {
//       window.location.href = this.portalUrl;
//       return false;
//     }
//   }


// }




