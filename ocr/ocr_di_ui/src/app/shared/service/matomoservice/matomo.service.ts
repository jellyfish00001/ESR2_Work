import { Injectable } from '@angular/core';
import { ConfigService } from '../config.service';
declare var _paq: any;
@Injectable({
  providedIn: 'root'
})
export class MatomoService {
   MATOMO_URL: string;
   SITE_ID: number;

  constructor(private configService: ConfigService) {
    let config = this.configService.getSpecificConfigure('config');
    this.MATOMO_URL = config.matomo.url;
    this.SITE_ID = config.matomo.siteId;
    this.initMatomo(this.MATOMO_URL, this.SITE_ID);

  }
  initMatomo(MATOMO_URL: string, SITE_ID: number) {
    (window as any)._paq = (window as any)._paq || [];
    // (window['_paq' as any]as unknown as any[]) = (window['_paq' as any]as unknown as any[]) || [];
    _paq.push(['setUserId', localStorage.getItem('userEmpno')]);
    _paq.push(['trackPageView']);
    _paq.push(['enableLinkTracking']);

    const u = MATOMO_URL;
    _paq.push(['setTrackerUrl', u + 'matomo.php']);
    _paq.push(['setSiteId', SITE_ID]);

    const d = document;
    const g = d.createElement('script');
    const s = d.getElementsByTagName('script')[0];
    g.type = 'text/javascript';
    g.async = true;
    g.src = u + 'matomo.js';
    if (s && s.parentNode) {
      s.parentNode.insertBefore(g, s);
    }

  }

  /**
   * 设置用户 ID
   * @param userId 用户 ID
   */
  setUserId(userId: any): void {
    _paq.push(['setUserId', userId]);
  }


  /**
   * Matomo 追踪页面记录
   * @param pageUrl 页面地址
   * @param title 页面标题
   */
  trackPageView(pageUrl: string, title: string) {
    // const _paq =(window as any)['_paq'] || [];
    this.setUserId(localStorage.getItem('userEmpno'));
    _paq.push(['setCustomUrl', pageUrl]);
    _paq.push(['setDocumentTitle', title]);
    _paq.push(['trackPageView']);
  }

   /**
   * Matomo 追踪事件记录
   * @param category 事件類別
   * @param action 事件行為
   * @param name  事件名稱
   * @param value 事件分數
   */
  public trackEvent(category: string, action: string, name?: string, value?: number) {
    this.setUserId(localStorage.getItem('userEmpno'));
    _paq.push(['trackEvent', category, action, name, value]);
  }


}
