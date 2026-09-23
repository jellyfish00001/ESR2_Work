import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { async } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

@Component({ standalone: false, 

  selector: 'app-query-formatting',
  templateUrl: './query-formatting.component.html',
  styleUrl: './query-formatting.component.less'
})
export class QueryFormattingComponent implements OnInit {
  model: string = '';
  sourceName: string = '';
  targetName: string = '';
  rule: string = '';
  rulelist: Array<{ label: string; value: string }> = [];
  isVisibleModal = false;
  @Output() dataChange = new EventEmitter<any>();
  @Output() sendSelectData = new EventEmitter<any>();
  @Output() showModalIsVisible: EventEmitter<any> = new EventEmitter<any>();
  @Input() modelFields: Array<any> = [];
  modelList: Array<{ label: string; value: string }> = [];
  sourceNameList: Array<{ label: string; value: string }> = [];

  constructor(private api: ApiService) {
        
      }

  ngOnInit(): void {
    // 初始化逻辑可以在这里添加
    this.initDataRuleList();
  }

  ngOnChanges(changes: any): void {
    if (changes['modelFields'] && changes['modelFields'].currentValue) {
      // 将 modelFields 中的 model 提取出来并去除重复，设置 modelList
      this.modelList = Array.from(new Set(this.modelFields.map(field => field.model)))
        .map(model => ({ label: model, value: model }));
    }
  }


  async addAgent() {
     this.isVisibleModal = true;
    this.showModalIsVisible.emit(this.isVisibleModal);
  }

  async queryData() {
     this.sendSelectData.emit({ model: this.model, sourceName: this.sourceName, 
      targetName: this.targetName, rule: this.rule });
  }

    bindModelChange(data: any) {
    this.model = data;
    //篩選出 modelFields 中符合 model 的項目，將 sourceName 提取出來並去除重複，並設置 sourceNameList
    this.sourceNameList = Array.from(new Set(this.modelFields.filter(field => field.model === this.model)
      .map(field => field.sourceName)))
      .map(sourceName => ({ label: sourceName, value: sourceName }));
    console.log('sourceNameList', this.sourceNameList);
  }

  async initDataRuleList() {
    let res: any = await this.api.getRuleList$Json();
    if (res && res.code === 200) {
      for (let i = 0; i < res.body.length; i++) {
        this.rulelist.push({ label: res.body[i].rule_name + "." + 
          res.body[i].description , value: res.body[i].rule_name });
      }
    }
  }

  bindDataChange(data: any) {
    this.rule = data;
  }

}
