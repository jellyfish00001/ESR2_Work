import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { ApiService } from 'src/app/shared/service/api.service';

@Component({ standalone: false, 

  selector: 'app-analysis-result-query',
  templateUrl: './analysis-result-query.component.html',
  styleUrl: './analysis-result-query.component.less'
})
export class AnalysisResultQueryComponent  implements OnInit {
  composeSelectedValue = '';
  composeSelectedLabel = '';
  modelSelectedValue = '';
  modelSelectedLabel = '';
    composeModelList: Array<any> = [];
    modelList: Array<any> = [];
    timeValue = null;
    @Input('timeDisabled') timeDisabled: boolean = false;

    @Output() sendSelectData = new EventEmitter<any>();
    @Output() showModalIsVisible: EventEmitter<any> = new EventEmitter<any>();
  constructor(private api: ApiService,) {
    this.queryComposeModel();
    this.queryModelList(this.composeSelectedValue);
  }
  ngOnInit() {
  }

  onEnterSearch(event: any) {
    this.queryData();
  }
  onEnterComposeSearch(selectedValue: any) {
    if (this.composeSelectedValue !== null) {
      this.queryModelList(this.composeSelectedValue);
      console.log("SelectedValue:",selectedValue);
    } 
  }

  queryData() {
    this.sendSelectData.emit({ composeModelId: this.composeSelectedValue, modelId: this.modelSelectedValue, timeValue: this.timeValue });
  }
  async queryComposeModel() {
    try {
      const respons = await this.api.getComposeModelList$Json();
      console.log("composeModelList:",respons);
      if (respons && respons.code == 200) {
        if (respons.body.length != 0) {
          for (let i = 0; i < respons.body.length; i++) {
            this.composeModelList.push(respons.body[i]);
            console.log(i ,respons.body[i]);
          }
        }
      }
    } catch (error) {
      console.log(error);
    }
  }

  async queryModelList(data?: any) {
    try {
      const respons = await this.api.getModelID$Json(data)
      if (respons && respons.code == 200) {
        if (respons.body.length != 0) {
          for (let i = 0; i < respons.body.length; i++) {
            this.modelList.push(respons.body[i]);
            console.log(i ,respons.body[i]);
          }
          console.log("modellist:",this.modelList);
        } 
      }
    } catch (error) {
      console.log(error);
    }
  }
  rangeOnChange(result: Date): void {
    console.log('dateOnChange: ', result);
  }
}
