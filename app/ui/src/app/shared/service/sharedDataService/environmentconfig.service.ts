import { Injectable } from '@angular/core';
// import { WebStorageStateStore } from 'oidc-client';
import { UserManagerSettings, WebStorageStateStore } from 'oidc-client';
import { ConfigLoaderService } from '../../utils/config-loader';
@Injectable({
  providedIn: 'root'
})
export class EnvironmentconfigService {

  constructor(private configService: ConfigLoaderService) { }
  authConfig = {
    api_url: this.configService.getSettings<string>('idmConfig.IDM_URL'),//config.IDM_URL,
    authority: this.configService.getSettings<string>('idmConfig.IDM_URL') + '/auth/', // idm 登录地址
    client_id: this.configService.getSettings<string>('idmConfig.CLIENT_ID'),  // idm 客户端标识
    client_secret: 'secret', //无秘钥不要开放
    redirect_uri: this.configService.getSettings<string>('idmConfig.APPURL_FOR_IDM') + '/#/callback',//'http://localhost:4200/#/callback',
    post_logout_redirect_uri: window.location.protocol + '//' + window.location.host, // 退出登录后跳转的地址
    // post_logout_redirect_uri: this.configService.getSettings<string>('idmConfig.APPURL_FOR_IDM') + '/#/callback',
    RequireClientSecret: false, // 有秘钥开放这个
    response_type: 'code', // 无秘钥
    // response_type: "id_token token", // 有秘钥配置
    silent_redirect_uri: window.location.protocol + '//' + window.location.host + '/#/silent',
    scope: 'openid profile api1 email', //'openid profile email',openid profile email api
    loadUserInfo: true, //获取用户的详细信息-客户端会自动向用户信息端点发送请求，以获取用户的详细信息并将其存储在用户对象中
    automaticSilentRenew: true, //自动静默刷新 -启用自动静默刷新令牌功能
    revokeAccessTokenOnSignout: true, //注销时撤销访问令牌
    filterProtocolClaims: false, //过滤协议声明 - 如果设置为 true，客户端会过滤掉一些协议相关的声明（如 iss、aud 等），只保留用户相关的声明。如果设置为 false，客户端会保留所有的声明
    // silentRequestTimeout:10000,
    userStore: new WebStorageStateStore({ store: window.localStorage }), //oidc-client 提供的一个实现，用于将用户信息存储在浏览器的 localStorage 或 sessionStorage 中。
    debug: this.configService.getSettings<boolean>('debug'),
    language: this.configService.getSettings<string[]>('language'),
    ismicroservices: window.location.host.includes("app-api") ? true : false,
    webUrl: window.location.host.includes("app-api") ? window.location.protocol + '//' + window.location.host + this.configService.getSettings<string>('RelativePath') : window.location.protocol + '//' + window.location.host,
    // ersUrl: this.configService.getSettings<string>('ersUrl') ? this.configService.getSettings<string>('ersUrl') : (window.location.host.includes("wzsapi") ? window.location.protocol + '//' + window.location.host + this.configService.getSettings<string>('RelativePath') : window.location.protocol + '//' + window.location.host),
    appUrl: this.configService.getSettings<string>('api'),

  }
}


// window.location 属性
// window.location 对象用于获取当前页面的地址 (URL)，并把浏览器重定向到新的页面。
// window.location 对象属性
// window.location 对象包含下列属性。您可以通过这些属性来获取当前 URL 的部分信息。
// 属性	描述
// window.location.href       返回当前页面的 URL。
// window.location.hostname   返回 web 主机的域名。
// window.location.pathname   返回当前页面的路径和文件名。
// window.location.protocol   返回 web 协议的名称。
// window.location.assign()   加载新的文档。
// window.location.reload()   重新加载当前文档。
// window.location.protocol   protocol 属性是一个可读可写的字符串，可设置或返回当前 URL 的协议。 例如，http、https、ftp 等等。
// window.location.host       host 属性是一个可读可写的字符串，可设置或返回主机名和当前 URL 的端口号。 例如，www.w3school.com:80。
// window.location.pathname   pathname 属性是一个可读可写的字符串，可设置或返回当前 URL 的路径部分。 例如，/default.htm。
// window.location.search     search 属性是一个可读可写的字符串，可设置或返回从问号 (?) 开始的 URL（查询部分）。 例如，?name=sonic。
// window.location.hash       hash 属性是一个可读可写的字符串，可设置或返回从井号 (#) 开始的 URL（锚部分）。 例如，#top。
// window.location.href       href 属性是一个可读可写的字符串，可设置或返回完整的 URL。
// window.location.origin     origin 属性返回一个包含协议名、斜杠和端口号的 URL
// window.location.port       port 属性是一个可读可写的字符串，可设置或返回 URL 的端口号。 例如，80。
// window.location.hostname   hostname 属性是一个可读可写的字符串，可设置或返回主机名。 例如，www.w3school.com。

// 假设当前页面的 URL 是 http://localhost:4200/home，那么：
// window.location.host 的值是 localhost:4200。
// 如果当前页面的 URL 是 https://example.com:8080/path，那么：
// window.location.host 的值是 example.com:8080。
