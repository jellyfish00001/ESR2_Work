import { Component, Input, OnInit, SimpleChanges } from '@angular/core';
import { Subscription } from 'rxjs';
import { MessageService } from 'src/app/shared/service/sharedDataService/message.service';

@Component({
  selector: 'app-data-status-msg',
  templateUrl: './data-status-msg.component.html',
  styleUrls: ['./data-status-msg.component.css']
})
export class DataStatusMsgComponent implements OnInit {
  // @Input() message: string | undefined;
  // @Input() type: 'success' | 'error' | 'info' | 'warning' | undefined;
  // @Input() visible: boolean = false;
  // @Input() duration: number = 3000; // 默认3秒后自动消失

  message: string | null = null;
  type: 'success' | 'error' | 'info' | 'warning' | null = null;
  visible: boolean = false

  private subscriptions: Subscription = new Subscription();
  constructor(private msgService: MessageService) { }

  ngOnInit() {
    this.subscriptions.add(this.msgService.message$.subscribe(message => this.message = message));
    this.subscriptions.add(this.msgService.messageType$.subscribe(type => this.type = type));
    this.subscriptions.add(this.msgService.visible$.subscribe(visible => this.visible = visible));
    // this.msgService.message$.subscribe(message => this.message = message);
    // this.msgService.messageType$.subscribe(type => this.type = type);
    // this.msgService.visible$.subscribe(visible => this.visible = visible);
  }
  // ngOnChanges(changes: SimpleChanges) {
  //   console.log('changes', changes);

  //   if (changes['visible'] && this.visible) {
  //     setTimeout(() => {
  //       this.visible = false;
  //     }, this.duration);
  //   }
  // }
  ngOnDestroy() {
    this.subscriptions.unsubscribe();
  }
  getIconClass() {
    switch (this.type) {
      case 'success':
        return 'icon-success';
      case 'error':
        return 'icon-error';
      case 'info':
        return 'icon-info';
      case 'warning':
        return 'icon-warning';
      default:
        return '';
    }
  }
}
