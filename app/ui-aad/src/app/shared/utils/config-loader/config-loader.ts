// 直接使用 configLoader 函数：简单直接，适用于简单的配置加载需求

// import { HttpClient } from '@angular/common/http';
// import { ConfigLoader } from '@ngx-config/core';
// import { ConfigHttpLoader } from '@ngx-config/http-loader';

// /**
//  * 設定檔載入功能
//  *
//  * @param http HTTP請求
//  * @return 回傳設定檔載入器
//  */
// export function configLoader(http: HttpClient): ConfigLoader {
//   return new ConfigHttpLoader(http, 'assets/configs/config.json');
// }

// 需要安装 npm install @ngx-config/core @ngx-config/http-loader
// { provide: APP_INITIALIZER, useFactory: configLoader, deps: [HttpClient], multi: true},
// 直接使用 configLoader 函数：简单直接，适用于简单的配置加载需求


// 使用服务 ConfigLoaderService：更灵活，适用于复杂的配置加载需求，服务可以封装更多的逻辑，例如处理错误、缓存配置等
// { provide: APP_INITIALIZER,useFactory: configureProvider,deps: [ConfigLoaderService],multi: true}



// 便捷控制eruda调试工具
/*
import { environment } from 'src/environments/environment';
  constructor(private http: HttpClient) {
    if (!environment.production) {
      const eruda = require('eruda');
      eruda.init();
    }
   }
*/
