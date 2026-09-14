import { Component, Input, OnInit } from '@angular/core';

@Component({
  selector: 'app-message-tip',
  templateUrl: './message-tip.component.html',
  styleUrls: ['./message-tip.component.css']
})
export class MessageTipComponent implements OnInit {
  @Input() showMsg: boolean = false;
  @Input() message: string = '操作成功！';
  constructor() { }

  ngOnInit() {
    this.preloadImage('assets/icons/wrapper.png');
  }
  preloadImage(url: string) {
    const img = new Image();
    img.src = url;
  }
}
