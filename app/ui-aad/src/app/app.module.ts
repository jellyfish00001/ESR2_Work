import { APP_INITIALIZER, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HTTP_INTERCEPTORS, HttpClient, HttpClientModule } from '@angular/common/http';
import { LOCAL_PROVIDER_TOKEN, NgZorroAntdMobileModule, zh_CN } from 'ng-zorro-antd-mobile';
import { ConfigLoaderService, i18nLoaderFactory, MsalDynamicService } from './shared/utils';
import { registerLocaleData } from '@angular/common';
import zh from '@angular/common/locales/zh';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { LoginModule } from './pages/login/login.module';

registerLocaleData(zh);

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    LoginModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    FormsModule,
    ReactiveFormsModule,
    HttpClientModule,
    NgZorroAntdMobileModule,
    TranslateModule.forRoot({
      defaultLanguage: 'zh_CN',
      loader: {
        provide: TranslateLoader,
        useFactory: i18nLoaderFactory,
        deps: [HttpClient],
      },
    })
  ],
  providers: [
    {
      provide: APP_INITIALIZER,
      useFactory: (configLoader: ConfigLoaderService, msalDynamic: MsalDynamicService) => () =>
        configLoader.loadConfig().toPromise().then(() => msalDynamic.initMsalInstance()),
      deps: [ConfigLoaderService, MsalDynamicService],
      multi: true
    },
    { provide: LOCAL_PROVIDER_TOKEN, useValue: zh_CN }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
