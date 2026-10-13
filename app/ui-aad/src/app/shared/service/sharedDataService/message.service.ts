import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BehaviorSubject, Subject, takeUntil } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MessageService {
  // 語言
  destroy$ = new Subject();
  tran: any = {};

  private messageSubject = new BehaviorSubject<string | null>(null);
  private messageTypeSubject = new BehaviorSubject<'success' | 'error' | 'info' | 'warning' | null>(null);
  private visibleSubject = new BehaviorSubject<boolean>(false);
  private timeoutId: any;

  message$ = this.messageSubject.asObservable();
  messageType$ = this.messageTypeSubject.asObservable();
  visible$ = this.visibleSubject.asObservable();

  constructor(private translate: TranslateService) {
    this.languageTranslate();
    // 多語言按鈕被切換時觸發
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
  }
  languageTranslate() {
    this.translate.get('common').subscribe((res) => {
      this.tran = res;
    });
  }

  showMessage(message: string, type: 'success' | 'error' | 'info' | 'warning', duration: number = 5000) {
    this.messageSubject.next(message);
    this.messageTypeSubject.next(type);
    this.visibleSubject.next(true);

     // 清除之前的定时器
     if (this.timeoutId) {
      clearTimeout(this.timeoutId);
    }

 // 设置新的定时器
    this.timeoutId = setTimeout(() => {
      this.visibleSubject.next(false);
      this.timeoutId = null; // 清除定时器引用
    }, duration);
  }

}
