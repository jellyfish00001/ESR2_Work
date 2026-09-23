import { Component, EventEmitter, OnInit, Output } from '@angular/core';

@Component({ standalone: false, 

  selector: 'app-query-compase-model',
  templateUrl: './query-compase-model.component.html',
  styleUrl: './query-compase-model.component.less'
})
export class QueryCompaseModelComponent implements OnInit {
  region= '';
  client_id='';
  com_model_id='';
  endPoint='';
    isVisibleModal = false;
    @Output() sendSelectData = new EventEmitter<any>();
    @Output() showModalIsVisible: EventEmitter<any> = new EventEmitter<any>();
  constructor() {}
  ngOnInit() {}
  addAgent() {
    this.isVisibleModal = true;
    this.showModalIsVisible.emit(this.isVisibleModal);
  }

  queryData() {
    this.sendSelectData.emit({ region: this.region, client_id: this.client_id,com_model_id: this.com_model_id, endPoint: this.endPoint});
  }
}
