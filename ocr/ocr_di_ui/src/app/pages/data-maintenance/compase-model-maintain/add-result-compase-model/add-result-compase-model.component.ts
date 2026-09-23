import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';

@Component({ standalone: false, 

  selector: 'app-add-result-compase-model',
  templateUrl: './add-result-compase-model.component.html',
  styleUrl: './add-result-compase-model.component.less'
})
export class AddResultCompaseModelComponent implements OnInit {
    /**
      * 弹出视窗状态
      */
    @Input('isVisibleModal') isVisibleModal: boolean = false;
    /**
     * 监听弹出视窗状态的变化
     */
    @Output() sendModalIsVisible: EventEmitter<boolean> = new EventEmitter<boolean>();
    /**
   * 视窗宽度
   */
    @Input('nzWidth') nzWidth: string = '500px';
    /**
     * 视窗头部标题
     */
    @Input('modalTitle') modalTitle!: string;
    @Input('subDataArray') subDataArray: Array<any> = [];
    @Input('addResult') content: string = '';
  
    @Output() addData = new EventEmitter<any>();
  constructor() { }
  ngOnInit() { }
  handleNewOk() {
    this.isVisibleModal = false;
  }
  handleCancel() {
    this.isVisibleModal = false;
  }

}
