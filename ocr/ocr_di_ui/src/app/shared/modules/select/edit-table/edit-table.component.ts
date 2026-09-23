import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges } from '@angular/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subscription } from 'rxjs';
import { NzScroll, OperationalBehavior } from 'src/app/shared/component/view/models/scroll';
import { ApiService } from 'src/app/shared/service/api.service';
import { RequestProgressService } from 'src/app/shared/service/request-progress.service';

@Component({ standalone: false, 

  selector: 'app-edit-table',
  templateUrl: './edit-table.component.html',
  styleUrl: './edit-table.component.less'
})
export class EditTableComponent implements OnInit {
  // checkgroup是否可选
  @Input('checkgroupDisabled') checkgroupDisabled: boolean = false;
  // 读取所有的键-数据类名
  objectKeys = Object.keys;
  strfy = JSON.stringify;
  subscription = new Subscription();
  /**
   * 是否手机端
   */
  isMobile: boolean = false;

  //是否顯示導航條功能---暂时用不到 -----------------------------***-S------------------------------------
  @Input('isShowCheckBar') isShowCheckBar: boolean = false;

  //checked選中后出現在table上的導航條按鈕選擇項
  @Input('checkBarButtonData')
  checkBarButtonData: Array<OperationalBehavior> = [
    {
      operationalTag: 'delete',
      operationalTitle: '删除'
    }
  ];
  //向父組件發送導航條上被操作的按鈕事件
  @Output() sendBarBtnOperational = new EventEmitter<any>();
  //  ----------------------------***-E-------------------------------------



  /*--------关于table 变量----------------------------------------------*/
  // 1.table theader標題
  @Input('headerArray') headerArray: Array<any> = [];
  /*
   2.table  tbody 數據
    這個對象數組必須包含2個key: 唯一識別當前數據的id和數據是否被選中的checked
  */
  @Input('listOfData') listOfData: Array<any> = [];
  // 3.table 操作按鈕数据
  @Input('operationalArray') operationalArray: Array<any> = [];
  // 4. 是否有操作
  @Input('isOperationFlag') isOperationFlag: boolean = true;
  /*5.
      設定每一列的寬度(包含固定在組建内的選擇框check和action的寬度, 即headerArray縂寬度+check+action寬度);
      固定前後列時,此屬性必須傳入
  */
  @Input('nzWidthConfig') nzWidthConfig: Array<string> = [];
  /*6. 指定滚动区域的宽高度*/
  @Input('nzScroll') nzScroll: NzScroll = { x: '', y: '' }; // 默認高度380px

  /*7. 是否有加載中效果*/
  @Input('isLoading') isLoading: boolean = false;



  /************************关于分页器的参数********************************************/
  // 页数选择器可选值
  @Input('pageSizeOptions') pageSizeOptions: Array<number> = [
    5, 10, 15, 20, 30, 45,
  ];
  //是否顯示分頁器
  @Input('showPagination') showPagination: boolean = true;
  //是否在前端对数据进行分页，如果在服务器分页数据或者需要在前端显示全部数据时传入 false
  @Input('frontPagination') frontPagination: boolean = true;
  //默認顯示 條/頁數
  @Input('pageSize') pageSize: number = 45;
  //当前页码
  currentIndex: number = 1;
  // 无数据时显示内容
  @Input('noResult') noResult: string = 'common.noResult';
  // tbale實時頁碼
  pageIndex: number = 1;
  // 手機端的當前頁碼
  @Input('mobilePageIndex') mobilePageIndex: number = 1;
  // 手機屏每一頁的個數
  mobilePages: number = 45;

  /************************************************************************* */


  // table 操作disable的回調函數
  @Input('disableEvent') disableEvent: any = null;

  // table 操作的行爲 ---暂时用不到
  @Input('operationalDisableArray') operationalDisableArray: any = [];

  @Input('operationalBehaviorArray') operationalBehaviorArray: Array<any> = this.operationalArray
  // 向父組件發送對應操作行的操作
  @Output() sendOperationalData = new EventEmitter<any>();
  /************************************************************************* */

  /*************************全选功能***********************************/
  // 是否全选
  // 是否選中全部數據，false代表只選擇當前頁的數據
  @Input('selectAllData') selectAllData: boolean = false;
  // 全選框的狀態
  allChecked: boolean = false;
  // 是否有checked功能
  @Input('isCheckFlag') isCheckFlag: boolean = false;
  // 全选框在全选或未全选的状态下的样式--只负责样式控制
  indeterminate = false;
  // 記錄選中數據的個數
  checkedDataCount: number = 0;

  /*******导数据*************************/
  // 导出选中的数据
  exportDataArray: Array<any> = [];
  // 向父組件發送選中的數據
  @Output() sendExportData = new EventEmitter<any>();


  /*********************tbody********************/
  //圖片縮略圖的相關設置
  imgIsVisible: boolean = false;
  bigImageData: string = '';
  // 點擊後td後，向父組件傳數據
  @Output() tdClickData = new EventEmitter<any>();

  /********************************************* */



  // 点击当前行删除/编辑，向父組件傳數據
  // 暂时没用到
  @Output() editCurrentLineData: EventEmitter<boolean> = new EventEmitter<boolean>();
  // 暂时没用到
  @Output() deletCurrentLineData: EventEmitter<boolean> = new EventEmitter<boolean>();

  // 主要用这个--修改和删除结合一个方法
  @Output() optionalTagData: EventEmitter<any> = new EventEmitter<any>();


  constructor(private api: ApiService, private message: NzMessageService, private requestProgressService: RequestProgressService) {
    // 監聽屏幕視窗width變化
    this.mobileScreen();
    window.addEventListener('resize', this.mobileScreen.bind(this), false);
    const requestStatus$ = this.requestProgressService.loadingStatus$.subscribe(
      (isLoading) => {
        this.isLoading = isLoading;
      }
    );
    this.subscription.add(requestStatus$);
  }

  ngOnInit() { }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['listOfData']) {
      this.listOfData = changes['listOfData'].currentValue;
    }
    if (changes['isOperationFlag']) {
      this.isOperationFlag = changes['isOperationFlag'].currentValue;
    }
    if (changes['operationalArray']) {
      this.operationalArray = changes['operationalArray'].currentValue;
    }
  }


  // 手机端
  mobileScreen() {
    if (window.innerWidth < 576) {
      this.isMobile = true;
    } else {
      this.isMobile = false;
    }
    // console.log(this.isMobile);
  }

  // ---------菜单栏---------------------------------------------------------
  // 用不到
  btnHasClick(tag: any) {
    console.log(tag);
    this.sendBarBtnOperational.emit({ tag });
  }
  // 用不到
  cancelChecked() {
    this.allChecked = false;
    this.indeterminate = false;
    this.onAllChecked(false);
  }
  // ------------------------------------------------------------------


  /********************************************************************************8 */
  /**
   * 页数改变时的回调函数
   * @param event 页数
   */

  onPageSizeChange(event: number): void {
    this.pageSize = event;
    // 儅頁面發生變化時清空單頁面數據全選
    if (!this.selectAllData && this.allChecked) {
      this.selectSingleTableData(true);
    }
    // console.log('页面大小改变为:', this.pageSize);
  }


  // 当前页面展示数据改变的回调函数
  currentPageDataChange(event: any) {
    if (this.disableEvent) {
      let operationalDisableArray = this.disableEvent(
        event,
        this.operationalDisableArray,
        this.pageIndex,
        this.pageSize
      );
      this.operationalDisableArray = operationalDisableArray;
    }
  }
  // 当前页码改变时的回调函数
  pageIndexChange(event: any) {
    this.pageIndex = event;
    // 儅頁面發生變化時清空單頁面數據全選
    if (!this.selectAllData && this.allChecked) {
      this.selectSingleTableData(false);
    }

    // 下面代碼僅在手機端調用
    if (this.isMobile) {
      this.mobileTableDataChange();
    }
  }
  /********************************************************************************8 */
  /****************单选行与多选方法************************ */
  // 數據全選
  onAllChecked(value: boolean): void {
    // 全選全部table的數據
    if (this.selectAllData) {
      this.selectAllTableData(value);
    } else {
      // 全選table當前展示頁面的全部數據
      this.selectSingleTableData(value);
    }
  }
  // 真正的全選
  selectAllTableData(value: boolean) {
    if (value) {
      this.listOfData.forEach((item) => (item.checked = true));
      this.allChecked = value;
      this.indeterminate = !value;
      this.exportDataArray = this.listOfData;
    } else {
      this.allChecked = value;
      this.listOfData.forEach((item) => (item.checked = false));
      this.exportDataArray = [];
    }
    // console.log('選中的數據\n', this.exportDataArray);
    this.checkedDataCount = this.exportDataArray.length;
    this.sendExportData.emit(this.exportDataArray);
  }
  // 虛假的單個table展示頁全選
  selectSingleTableData(value: boolean) {
    // 獲取table當前頁的數據
    let allSinglePageData: any = [];
    const tableIndexStart: number = (this.currentIndex - 1) * this.pageSize;
    const tableIndexEnd: number =
      this.currentIndex * this.pageSize > this.listOfData.length
        ? this.listOfData.length
        : this.currentIndex * this.pageSize;
    allSinglePageData = this.listOfData.slice(tableIndexStart, tableIndexEnd);
    // console.log('當前頁的選中數據: \n', allSinglePageData);

    if (value) {
      allSinglePageData.forEach((item: any) => (item.checked = true));
      this.allChecked = value;
      this.indeterminate = !value;
      this.exportDataArray = allSinglePageData;
    } else {
      this.allChecked = value;
      this.listOfData.forEach((item) => (item.checked = false));
      this.exportDataArray = [];
    }
    // console.log('選中的數據\n', this.exportDataArray);
    this.checkedDataCount = this.exportDataArray.length;
    this.sendExportData.emit(this.exportDataArray);
  }
  // 單行數據被選中
  refreshStatus(data: any): void {
    this.updateCheckData(data);
    this.allChecked = this.listOfData.every((item) => item.checked);
    this.indeterminate =
      this.listOfData.some((item) => item.checked) && !this.allChecked;
    if (data.checked) {
      // 存入數組
      this.exportDataArray.push(data);
    } else {
      // 從數組中刪除
      if (this.exportDataArray.length) {
        this.exportDataArray = this.exportDataArray.filter(
          (res) => res.id !== data.id
        );
      }
    }
    // console.log('選中的數據\n', this.exportDataArray);
    this.checkedDataCount = this.exportDataArray.length;
    this.sendExportData.emit(this.exportDataArray);
  }
  // 子項選中check狀態切換
  updateCheckData(data: any) {
    this.listOfData.forEach(async (item) => {
      if (item.id === data.id) {
        item.checked = !item.checked;
      }
    });
  }
  /**********************************************************************************/
  // table選項操作的方法---暂时没用到
  operationalFunc(data: any, optionalTag: string, key?: number) {
    this.sendOperationalData.emit({ optionalTag, data, key });
  }


  // 點擊縮略圖展示大圖
  async showBigImage(data: any) {
    this.bigImageData = '';
   // const baseimage = await this.uploadBaseImage(data);
   // this.readBlobAsDataURL(baseimage);
    // const res = await this.api.initOrgetHome$Json({ id: data.id });
    // if (res && res.code == 200) {
    //   const innitData = res.body[0];
    //   this.imgIsVisible = true;
    //   this.bigImageData = innitData.baseimage;
    // } else {
    //   this.imgIsVisible = false;
    //   this.message.create('error', '圖片加載失敗！');// 显示服务器错误消息
    // }
    this.imgIsVisible = true;
    // this.bigImageData = data;
  }



  private readBlobAsDataURL(blob: Blob) {
    const reader = new FileReader();
    reader.onload = (event: any) => {
      this.bigImageData = event.target.result;
    };
    reader.readAsDataURL(blob);
  }


  handleCancel(): void {
    this.imgIsVisible = false;
  }


  // 手機端嗎數據發生變化時
  mobileTableDataChange() {
    // 獲取當前手機頁展示的數據
    if (this.isMobile) {
      let currentMobileData: any = [];
      const tableIndexStart: number =
        (this.mobilePageIndex - 1) * this.mobilePages;
      const tableIndexEnd: number =
        this.mobilePageIndex * this.mobilePages > this.listOfData.length
          ? this.listOfData.length
          : this.mobilePageIndex * this.mobilePages;
      currentMobileData = this.listOfData.slice(tableIndexStart, tableIndexEnd);
      console.log('當前手機頁的選中數據: \n', currentMobileData);
      if (this.disableEvent) {
        let operationalDisableArray = this.disableEvent(
          currentMobileData,
          this.operationalDisableArray,
          this.mobilePageIndex,
          this.mobilePages
        );
        this.operationalDisableArray = operationalDisableArray;
      }
    }
  }
  // td显示内容为按钮绑定事件
  singlePenPrint(event: any) {
    this.tdClickData.emit(event);
  }

  // 用不到
  log(value: string[]): void {
    console.log("g", value);
  }
  checkGroup(value: object[]): void {
    console.log("b", value);
  }

  // 删除、编辑按钮功能键方法 （当为按钮模式时）暂时用不到 ------------------------------------------------
  btnHasClick1(e: any, data: any) {
    console.log("y", e, data);
  }


  // 暂时用不到
  deleSelectData(data: any): void {
    console.log(data);
    this.deletCurrentLineData.emit(data);
    // this.message.info('click confirm');
    // this.message
    //   .loading('Action in progress', { nzDuration: 2500 })
    //   .onClose!.pipe(
    //     concatMap(() => this.message.success('Loading finished', { nzDuration: 2500 }).onClose!),
    //     concatMap(() => this.message.error('Loading finished', { nzDuration: 2500 }).onClose!),
    //     concatMap(() => this.message.info('Loading finished is finished', { nzDuration: 2500 }).onClose!)
    //   )
    //   .subscribe(() => {
    //     console.log('All completed!');
    //   });
  }


  // 删除，编辑都是一个方法，回传选中的当前行数据给引用的组件接收
  operationalFunct(data: any, optionalTag: string) {
    this.optionalTagData.emit({ data, optionalTag });
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
}

