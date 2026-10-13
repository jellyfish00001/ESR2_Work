import { HttpClient } from '@angular/common/http';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';

/**
 * 語系設定載入提供者
 *
 * @param http HTTP請求
 * @return 回傳語系設定載入提供者
 */
export function i18nLoaderFactory(http: HttpClient): TranslateHttpLoader {
  return new TranslateHttpLoader(http, '/assets/i18n/', '.json');
}
