import { Component, EventEmitter, OnInit, Output } from '@angular/core';

@Component({ standalone: false, 

  selector: 'app-query',
  templateUrl: './query.component.html',
  styleUrl: './query.component.less'
})
export class QueryComponent implements OnInit {

  eaid = '';
  systemName = '';
  isVisibleModal = false;
  @Output() sendSelectData = new EventEmitter<any>();
  @Output() showModalIsVisible: EventEmitter<any> = new EventEmitter<any>();

  constructor() { }
  ngOnInit() {

  }

  addAgent() {
    this.isVisibleModal = true;
    this.showModalIsVisible.emit(this.isVisibleModal);
  }

  queryData() {
    this.sendSelectData.emit({ eaid: this.eaid, systemName: this.systemName});
  }
}
