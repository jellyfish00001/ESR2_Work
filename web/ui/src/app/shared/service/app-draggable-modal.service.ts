import { Injectable, NgZone, OnDestroy } from '@angular/core';

/**
 * Modal 行為層 全站共用、以 class 控制
 *
 * 使用方式：
 * - 拖曳：預設全站啟用（所有 Modal 都可拖），可用 `app-modal-no-drag` 排除。
 * - 背景滾動：預設全站啟用（Modal 開啟時可用滑輪捲動背後頁面/表格），可用 `app-modal-no-bg-scroll` 排除。
 * - 縮放：需在 `nzWrapClassName` 加上 `app-resizable-modal`（可用 `app-modal-no-resize` 排除）。
 * - 初始尺寸：`app-modal-size-(sm|md|lg|xl)`、`app-modal-height-(sm|md|lg|xl)`（選用）。
 *
 * 本 service 由 `AppComponent` 建構時注入即可自動啟動監聽。
 *
 * 實作說明：
 * - ng-zorro 的 Modal 內容掛在 overlay，無法用單一 Angular directive 綁在 template host。
 * - 以 MutationObserver 掃描 DOM，對符合 `.ant-modal-wrap.app-draggable-modal` 的節點綁定標題列拖曳。
 * - 拖曳目標為最近的 `.cdk-overlay-pane`（與 CDK overlay 結構一致；不依賴額外 npm 安裝）。
 */
@Injectable({ providedIn: 'root' })
export class AppDraggableModalService implements OnDestroy {
  private static readonly WRAP_SELECTOR = '.ant-modal-wrap:not(.app-modal-no-drag)';
  private static readonly ANY_MODAL_WRAP_SELECTOR = '.ant-modal-wrap';
  private static readonly RESIZABLE_WRAP_SELECTOR = '.ant-modal-wrap.app-resizable-modal:not(.app-modal-no-resize)';
  /** nz-select / picker 等下拉層（掛在 cdk-overlay，不在 .ant-modal DOM 內） */
  private static readonly OVERLAY_DROPDOWN_SELECTOR =
    '.ant-select-dropdown, .ant-picker-dropdown, .ant-dropdown-menu, .ant-cascader-menus, .ant-tree-select-dropdown';

  private observer: MutationObserver | null = null;
  private readonly disposers = new Map<HTMLElement, () => void>();
  private wheelListenerBound = false;
  private readonly onWheelCapture = (e: WheelEvent) => this.handleWheelCapture(e);

  constructor(private readonly ngZone: NgZone) {
    this.start();
  }
  /**
   * 釋放資源
   */
  ngOnDestroy(): void {
    this.stop();
  }
  /**
   * 啟動監聽
   */
  private start(): void {
    if (this.observer) {
      return;
    }
    // 在 Angular 外部執行，避免 Angular 的 zone 影響
    this.ngZone.runOutsideAngular(() => {
      this.observer = new MutationObserver(() => this.sync());
      this.observer.observe(document.body, { childList: true, subtree: true });

      // 彈窗開啟時仍可用滑輪捲動「彈窗背後」頁面
      // Modal 的 mask/wrap 會吃掉 wheel 事件，因此在 capture 階段攔截並轉成 window.scrollBy
      if (!this.wheelListenerBound) {
        document.addEventListener('wheel', this.onWheelCapture, { capture: true, passive: false });
        this.wheelListenerBound = true;
      }
    });

    this.sync();
  }
  /**
   * 停止監聽
   */
  private stop(): void {
    this.observer?.disconnect();
    this.observer = null;
    this.disposers.forEach((d) => d());
    this.disposers.clear();

    if (this.wheelListenerBound) {
      document.removeEventListener('wheel', this.onWheelCapture, { capture: true } as any);
      this.wheelListenerBound = false;
    }
  }
  /**
   * 同步綁定狀態
   */
  private sync(): void {
    const wraps = Array.from(document.querySelectorAll<HTMLElement>(AppDraggableModalService.WRAP_SELECTOR));

    for (const wrap of wraps) {
      this.ensureBound(wrap);
    }
    // 縮放 handle
    const resizableWraps = Array.from(document.querySelectorAll<HTMLElement>(AppDraggableModalService.RESIZABLE_WRAP_SELECTOR));
    for (const wrap of resizableWraps) {
      this.ensureResizable(wrap);
    }
    // 清理 disposers
    for (const [wrap, dispose] of Array.from(this.disposers.entries())) {
      if (!document.contains(wrap)) {
        dispose();
        this.disposers.delete(wrap);
      }
    }
  }
  /**
   * 確保綁定
   */
  private ensureBound(wrap: HTMLElement): void {
    if (this.disposers.has(wrap)) {
      return;
    }
    // 找到 header 和 modal
    const header = wrap.querySelector<HTMLElement>('.ant-modal-header');
    const modal = wrap.querySelector<HTMLElement>('.ant-modal');
    if (!header || !modal) {
      return;
    }
    // 綁定 pointer down 事件
    const onPointerDown = (e: PointerEvent) => {
      if (e.pointerType === 'mouse' && e.button !== 0) {
        return;
      }
      const target = e.target as HTMLElement | null;
      if (target?.closest?.('.ant-modal-close')) {
        return;
      }

      const startClientX = e.clientX;
      const startClientY = e.clientY;

      // 原先全域覆寫 `.ant-modal { display:flex; align-items:center; height:100% }` 會讓 pane 位移不直觀
      // 因此直接移動 `.ant-modal` 本體（以 transform 疊加），視覺上最穩定
      const startTranslate = this.getTranslate(modal);
      modal.style.willChange = 'transform';

      const onMove = (ev: PointerEvent) => {
        const dx = ev.clientX - startClientX;
        const dy = ev.clientY - startClientY;
        modal.style.transform = `translate3d(${startTranslate.x + dx}px, ${startTranslate.y + dy}px, 0)`;
      };

      const onUp = () => {
        document.removeEventListener('pointermove', onMove, true);
        document.removeEventListener('pointerup', onUp, true);
        modal.style.willChange = '';
      };

      document.addEventListener('pointermove', onMove, true);
      document.addEventListener('pointerup', onUp, true);
      try {
        header.setPointerCapture(e.pointerId);
      } catch {
        // ignore
      }
      e.preventDefault();
    };

    header.addEventListener('pointerdown', onPointerDown);

    const dispose = () => {
      header.removeEventListener('pointerdown', onPointerDown);
    };

    this.disposers.set(wrap, dispose);
  }
  /**
   * 確保縮放
   */
  private ensureResizable(wrap: HTMLElement): void {
    // 重複呼叫時避免重複插入 handle
    if (wrap.querySelector('.app-modal-resize-handle')) {
      return;
    }
    const modal = wrap.querySelector<HTMLElement>('.ant-modal');
    const content = wrap.querySelector<HTMLElement>('.ant-modal-content');
    if (!modal || !content) {
      return;
    }

    // 讓 handle 的 absolute 以 content 為定位基準
    const prevPosition = content.style.position;
    if (!prevPosition) {
      content.style.position = 'relative';
    }

    const handle = document.createElement('div');
    handle.className = 'app-modal-resize-handle';
    handle.setAttribute('aria-label', 'Resize modal');
    content.appendChild(handle);

    const onPointerDown = (e: PointerEvent) => {
      if (e.pointerType === 'mouse' && e.button !== 0) {
        return;
      }
      e.preventDefault();
      e.stopPropagation();

      // 控制尺寸以 `.ant-modal` 為主，並搭配 `.app-resizable-modal` 覆寫全域置中 flex 規則
      const rect = modal.getBoundingClientRect();
      const startX = e.clientX;
      const startY = e.clientY;
      const startW = rect.width;
      const startH = rect.height;

      // 設定初始 width/height：直接調整 modal
      modal.style.width = `${startW}px`;
      modal.style.height = `${startH}px`;
      modal.style.maxWidth = '95vw';
      modal.style.maxHeight = '95vh';
      modal.style.willChange = 'width, height';
      content.style.width = '100%';
      content.style.height = '100%';

      const onMove = (ev: PointerEvent) => {
        const dx = ev.clientX - startX;
        const dy = ev.clientY - startY;
        const nextW = Math.max(360, startW + dx);
        const nextH = Math.max(200, startH + dy);
        modal.style.width = `${nextW}px`;
        modal.style.height = `${nextH}px`;
      };

      const onUp = () => {
        document.removeEventListener('pointermove', onMove, true);
        document.removeEventListener('pointerup', onUp, true);
        modal.style.willChange = '';
      };

      document.addEventListener('pointermove', onMove, true);
      document.addEventListener('pointerup', onUp, true);
      try {
        handle.setPointerCapture(e.pointerId);
      } catch {
      }
    };

    handle.addEventListener('pointerdown', onPointerDown);

    // 跟著 wrap 清理即可（wrap 被移除時 sync 會把 disposers 清理掉；這裡用一次性監聽即可）
    const cleanup = () => {
      handle.removeEventListener('pointerdown', onPointerDown);
      if (handle.parentElement) handle.parentElement.removeChild(handle);
    };
    // 紀錄在同一個 disposers map，讓 wrap 消失時一起清理
    const existingDispose = this.disposers.get(wrap);
    this.disposers.set(wrap, () => {
      existingDispose?.();
      cleanup();
    });
  }
  /**
   * 解析位移
   */
  private getTranslate(el: HTMLElement): { x: number; y: number } {
    const t = window.getComputedStyle(el).transform;
    if (!t || t === 'none') {
      return { x: 0, y: 0 };
    }
    // matrix(a,b,c,d,tx,ty)
    const m2d = t.match(/^matrix\((.+)\)$/);
    if (m2d) {
      const parts = m2d[1].split(',').map((p) => Number(p.trim()));
      if (parts.length === 6 && parts.every((n) => Number.isFinite(n))) {
        return { x: parts[4] ?? 0, y: parts[5] ?? 0 };
      }
    }
    // matrix3d(..., tx, ty, tz)
    const m3d = t.match(/^matrix3d\((.+)\)$/);
    if (m3d) {
      const parts = m3d[1].split(',').map((p) => Number(p.trim()));
      if (parts.length === 16 && parts.every((n) => Number.isFinite(n))) {
        return { x: parts[12] ?? 0, y: parts[13] ?? 0 };
      }
    }

    return { x: 0, y: 0 };
  }
  /**
   * 處理滑輪
   */
  private handleWheelCapture(e: WheelEvent): void {
    // 沒有任何 modal 時不處理
    if (!document.querySelector(AppDraggableModalService.ANY_MODAL_WRAP_SELECTOR)) {
      return;
    }
    // 若任一 Modal 明確要求不允許背景滾動，則不進行 wheel 轉發（避免破壞既有行為）
    if (document.querySelector('.ant-modal-wrap.app-modal-no-bg-scroll')) {
      return;
    }

    const target = e.target as HTMLElement | null;
    if (!target) {
      return;
    }

    // 下拉選單掛在 cdk-overlay（不在 .ant-modal 內），勿將滾輪轉發至背景 .content-body
    const dropdownRoot = target.closest<HTMLElement>(AppDraggableModalService.OVERLAY_DROPDOWN_SELECTOR);
    if (dropdownRoot) {
      const scrollTarget = this.findScrollableInOverlayDropdown(target, dropdownRoot);
      if (scrollTarget) {
        scrollTarget.scrollTop += e.deltaY;
        scrollTarget.scrollLeft += e.deltaX;
      }
      e.preventDefault();
      e.stopPropagation();
      return;
    }

    // 若滑輪發生在 modal 內容內：
    // - 預設瀏覽器會找「最近可捲動祖先」來捲動；但彈窗常有 overflow:hidden 的包裹層，
    //   會導致滑輪冒泡到背景 `.content-body`，看起來像「table 無法滾、只會滾背景」
    // - 這裡改成：優先捲動「彈窗內最近的可捲動容器」（例如 ant-table-body / ant-modal-body）
    const modalRoot = target.closest<HTMLElement>('.ant-modal');
    if (modalRoot) {
      const scrollTarget = this.findScrollableInModal(target, modalRoot);
      if (scrollTarget) {
        scrollTarget.scrollTop += e.deltaY;
        scrollTarget.scrollLeft += e.deltaX;
        e.preventDefault();
        e.stopPropagation();
      }
      return;
    }

    // 滑輪發生在 mask / wrap / overlay 空白處：改為捲動「遮罩底下」實際的可捲動容器
    if (target.closest('.ant-modal-wrap') || target.closest('.ant-modal-mask') || target.closest('.cdk-overlay-container')) {
      const underlying = this.findUnderlyingElement(e.clientX, e.clientY);
      const scrollable = underlying ? this.findScrollableContainer(underlying) : null;
      if (scrollable) {
        scrollable.scrollTop += e.deltaY;
        scrollable.scrollLeft += e.deltaX;
      } else {
        const contentBody = document.querySelector<HTMLElement>('.content-body');
        if (contentBody) {
          contentBody.scrollTop += e.deltaY;
          contentBody.scrollLeft += e.deltaX;
        } else if (document.scrollingElement) {
          document.scrollingElement.scrollTop += e.deltaY;
          document.scrollingElement.scrollLeft += e.deltaX;
        } else {
          window.scrollBy({ top: e.deltaY, left: e.deltaX, behavior: 'auto' });
        }
      }
      e.preventDefault();
      e.stopPropagation();
    }
  }
  /**
   * 取得遮罩下方元素
   */
  private findUnderlyingElement(x: number, y: number): HTMLElement | null {
    // elementsFromPoint 由上到下，略過 overlay/mask，取下一個可用元素
    const els = document.elementsFromPoint(x, y) as HTMLElement[];
    for (const el of els) {
      if (!el) continue;
      if (el.closest('.cdk-overlay-container') || el.classList.contains('ant-modal-mask') || el.classList.contains('ant-modal-wrap')) {
        continue;
      }
      return el;
    }
    return null;
  }
  /**
   * 尋找背景可捲動容器
   */
  private findScrollableContainer(from: HTMLElement): HTMLElement | null {
    // 優先 table body（背景頁 table 最常見）
    const direct = from.closest<HTMLElement>('.ant-table-body, .ant-table-content, .content-body');
    if (direct && this.isScrollable(direct)) {
      return direct;
    }
    let el: HTMLElement | null = from;
    while (el) {
      if (this.isScrollable(el)) return el;
      el = el.parentElement;
    }
    return null;
  }
  /**
   * 尋找 overlay 下拉選單內可捲動容器（如 nz-select 虛擬清單）
   */
  private findScrollableInOverlayDropdown(from: HTMLElement, dropdownRoot: HTMLElement): HTMLElement | null {
    let el: HTMLElement | null = from;
    while (el && dropdownRoot.contains(el)) {
      if (this.isScrollable(el)) {
        return el;
      }
      el = el.parentElement;
    }

    const holder = dropdownRoot.querySelector<HTMLElement>(
      '.rc-virtual-list-holder, .cdk-virtual-scroll-viewport'
    );
    if (holder && this.isScrollable(holder)) {
      return holder;
    }

    return null;
  }

  /**
   * 尋找彈窗內可捲動容器
   */
  private findScrollableInModal(from: HTMLElement, modalRoot: HTMLElement): HTMLElement | null {
    // 常見可捲動容器優先（ng-zorro table / modal body）
    const direct = from.closest<HTMLElement>('.ant-table-body, .ant-table-content, .ant-modal-body');
    if (direct && modalRoot.contains(direct) && this.isScrollable(direct)) {
      return direct;
    }
    // 往上找任何可捲動父元件
    let el: HTMLElement | null = from;
    while (el && el !== modalRoot) {
      if (this.isScrollable(el)) {
        return el;
      }
      el = el.parentElement;
    }
    // 退而求其次：modal body
    const body = modalRoot.querySelector<HTMLElement>('.ant-modal-body');
    if (body && this.isScrollable(body)) {
      return body;
    }
    return null;
  }
  /**
   * 判斷是否可捲動
   */
  private isScrollable(el: HTMLElement): boolean {
    const style = window.getComputedStyle(el);
    const overflowY = style.overflowY;
    const overflowX = style.overflowX;
    const canScrollY = (overflowY === 'auto' || overflowY === 'scroll') && el.scrollHeight > el.clientHeight + 1;
    const canScrollX = (overflowX === 'auto' || overflowX === 'scroll') && el.scrollWidth > el.clientWidth + 1;
    return canScrollY || canScrollX;
  }
}
