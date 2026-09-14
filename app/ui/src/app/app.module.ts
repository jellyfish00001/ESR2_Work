import { APP_INITIALIZER, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { LOCAL_PROVIDER_TOKEN, NgZorroAntdMobileModule, zh_CN } from 'ng-zorro-antd-mobile';
import { firstValueFrom } from 'rxjs';
import { ConfigLoaderService, i18nLoaderFactory } from './shared/utils';
import { registerLocaleData } from '@angular/common';
import zh from '@angular/common/locales/zh';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { CallbackComponent } from './core/components/callback/callback.component';
import { SilentComponent } from './core/components/silent/silent.component';

registerLocaleData(zh);

@NgModule({
  declarations: [
    AppComponent,
    CallbackComponent,
    SilentComponent
  ],
  imports: [
    BrowserModule,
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
      useFactory: (configLoaderService: ConfigLoaderService) => function () {
        return configLoaderService.loadConfig();
      },
      deps: [ConfigLoaderService],
      multi: true
    },
    // { provide: APP_INITIALIZER, useFactory: configFactory, deps: [HttpClient], multi: true},
    { provide: LOCAL_PROVIDER_TOKEN, useValue: zh_CN }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
