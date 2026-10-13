// import { Injectable } from '@angular/core';
// import * as Crypto from 'crypto-js';
// import { jwtDecode } from 'jwt-decode';
// import * as jwt from 'jsonwebtoken';
// import * as jsrsasign from 'jsrsasign';
// import { ConfigLoaderService } from '../../utils';
// import { DES, enc, mode, pad } from 'crypto-js';
// @Injectable({
//   providedIn: 'root'
// })
// export class CryptoService {
//   public key!: any;
//   public iv!: any;
//   private PortalClientID: string;
//   // private secretKey = Crypto.lib.WordArray.random(64 / 8).toString(Crypto.enc.Hex);
//   private secretKey = 'a1619ba8f58e7c05';

//   private keyHex:any//密钥

//   constructor(
//     private configLoader: ConfigLoaderService
//   ) {
//     this.keyHex = enc.Utf8.parse('ERSand2022');
//     this.iv = Crypto.enc.Utf8.parse('o08YQii9QF5MuzYj');//迁移量,十六进制数,ECB模式不用
//     this.key = Crypto.enc.Utf8.parse('o08YQii9QF5MuzYj');//密钥
//     this.PortalClientID = this.configLoader.getConfig().PortalClientID;
//   }


// /**
//    * DES加密
//    * @param {string} data 待加密字符串
//    * @description 用于对字符串加密
//    * @return {String} 加密后的字符串
//    */
// encrypt(data: string): string {
//   let encrypted = DES.encrypt(data, this.keyHex, {
//     mode: mode.ECB,
//     padding: pad.Pkcs7
//   })
//   return encrypted.toString();
// }

// /**
//  * DES解密
//  * @param {String} data 待解密字符串
//  * @description 用于对加密串的解密
//  * @return {String} 解密后的字符串
//  */
// decrypt(data: string): string {
//   let decrypted = DES.decrypt(data, this.keyHex, {
//     mode: mode.ECB,
//     padding: pad.Pkcs7
//   })
//   return enc.Utf8.stringify(decrypted);
// }



//   /**
//    * DES加密
//    * @param {Object} data 加密对象
//    * @description 用于对ws通讯内容的加密
//    * @return {String} 加密后的字符串
//    */
//   // encrypt(data: any) {
//   //   let res = Crypto.AES.encrypt(JSON.stringify(data), this.key, {
//   //     iv: this.iv,
//   //     mode: Crypto.mode.CBC,
//   //     padding: Crypto.pad.Pkcs7
//   //   }).ciphertext.toString();
//   //   return res;
//   // }

//   /**
//    * DES解密
//    * @param {String} data 解密对象
//    * @description 用于对ws通讯内容的解密
//    * @return {String} 解密后的对象字符串，可用JSON转为对象
//    */
//   // decrypt(data: any) {
//   //   let res = Crypto.AES.decrypt({
//   //     ciphertext: Crypto.enc.Hex.parse(data),
//   //   } as any, this.key, {
//   //     iv: this.iv,
//   //     mode: Crypto.mode.CBC,
//   //     padding: Crypto.pad.Pkcs7
//   //   })
//   //   return Crypto.enc.Utf8.stringify(res);
//   // }

//   /* 加密方法 */
//   encryptAes(source: any) {
//     const srcs = Crypto.enc.Utf8.parse(source);
//     const encrypted = Crypto.AES.encrypt(srcs, this.key, {
//       iv: this.iv,
//       mode: Crypto.mode.CBC,
//       padding: Crypto.pad.Pkcs7
//     });
//     return Crypto.enc.Base64.stringify(encrypted.ciphertext);
//   }

//   /* 解密方法 */
//   decryptDes(source: any) {
//     const encryptedHexStr = Crypto.enc.Base64.parse(source);
//     const srcs = Crypto.enc.Base64.stringify(encryptedHexStr);
//     const decrypt = Crypto.AES.decrypt(srcs, this.key, {
//       iv: this.iv,
//       mode: Crypto.mode.CBC,
//       padding: Crypto.pad.Pkcs7
//     });
//     const decryptedStr = decrypt.toString(Crypto.enc.Utf8);
//     return decryptedStr;
//   }
//   /**
//    * 解密portal返回的idToken信息
//    * @param idToken
//    * @returns
//    */
//   public decryptPortal(idToken: string, isGetLang?: Boolean): string {
//     const userInfo: any = jwtDecode(idToken);
//     if (userInfo.aud === this.PortalClientID) {
//       if (isGetLang) {
//         return userInfo.locale || "zh-CN";
//       } else {
//         return userInfo.emplid || userInfo.name.split('/')[0];
//       }
//     }
//     return '';
//   }

//   // 加密token
//   encodeToken(emplid: any): string {
//     const header = { alg: 'HS256', typ: 'JWT' };
//     const sHeader = JSON.stringify(header);
//     const now = Math.floor(Date.now() / 1000);
//     const expiresIn = 28800; // 1小时
//     const sPayload = JSON.stringify({emplid, exp: now + expiresIn });
//     return jsrsasign.KJUR.jws.JWS.sign('HS256', sHeader, sPayload, this.secretKey);
//   }


//     /**
//    * 解密portal返回的idToken信息
//    * @param idToken
//    * @returns
//    */
//     public decryptPortalUser(idToken: string, isGetLang?: Boolean): string {
//       const userInfo: any = jwtDecode(idToken);
//       // if (userInfo.aud === this.PortalClientID) {
//        return userInfo.exp;
//       // }
//       // return '';
//     }

// }
