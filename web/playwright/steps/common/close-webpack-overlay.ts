/** 原中文檔名：關閉WebpackOverlay若存在 — 關閉 Webpack 錯誤 Overlay（若存在） */
import { Page } from '@playwright/test';

/**
 * 關閉 Angular webpack-dev-server 錯誤 overlay（會攔截 pointer events）
 */
export async function 關閉WebpackOverlay若存在(page: Page): Promise<void> {
  await page.evaluate(() => {
    const iframe = document.getElementById('webpack-dev-server-client-overlay');
    if (iframe?.parentElement) {
      iframe.parentElement.removeChild(iframe);
    }
    document
      .querySelectorAll('iframe#webpack-dev-server-client-overlay, #webpack-dev-server-client-overlay')
      .forEach((el) => el.remove());
  }).catch(() => undefined);
}
