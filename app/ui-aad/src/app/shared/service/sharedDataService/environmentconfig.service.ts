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
    webUrl: window.location.host.includes("app-api") ? window.location.protocol + '//' + window.location.host + this.configService.getSettings<string>('RelativePath') : window.location.protocol + '//' + window.location.host,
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
