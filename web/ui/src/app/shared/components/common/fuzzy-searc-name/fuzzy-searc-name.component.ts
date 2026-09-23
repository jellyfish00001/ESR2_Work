import { Component,OnInit,Input,Output,EventEmitter,SimpleChanges,OnChanges} from '@angular/core';
import { debounceTime,distinctUntilChanged,switchMap,catchError} from 'rxjs/operators';
import { BehaviorSubject } from 'rxjs';
import { EmplidData } from '../../../classes/data-item'
import { resultfulAPI } from 'src/app/shared/httpApi/resultfulAPI';

@Component({
  standalone: false,
  selector: 'app-fuzzy-searc-name',
  templateUrl: './fuzzy-searc-name.component.html',
  styleUrls: ['./fuzzy-searc-name.component.scss']
})
export class FuzzySearcNameComponent implements OnInit, OnChanges {

  @Input() selectedUser: EmplidData | null = null; // 當前選中用戶（從父元件傳入）
  @Output() selectedUserChange = new EventEmitter<EmplidData | null>(); // 用戶選擇改變事件，通知父元件更新
  @Output() userSelected = new EventEmitter<EmplidData | null>(); // 另一個事件通知父元件選定用戶

  searchChange$ = new BehaviorSubject<string>(''); // 當前輸入值流
  employeeInfoList: EmplidData[] = []; // 員工列表數據
  isLoading = false; // 加載狀態

  constructor(private resultfulAPI: resultfulAPI) {}

  ngOnInit(): void {
    // 監聽 searchChange$ 流的變化，處理查詢功能
    this.searchChange$
      .pipe(
        debounceTime(300), // 延遲 300ms，防止頻繁觸發
        distinctUntilChanged(), // 忽略重複的輸入值
        switchMap((keyword) => {
          if (keyword.length < 2) {
            this.employeeInfoList = []; // 輸入過短則直接清空結果
            return [];
          }
          this.isLoading = true;
          return this.resultfulAPI.getEmployeeInfoList(keyword); // API 查詢
        }),
        catchError(() => {
          this.isLoading = false;
          return [];
        })
      )
      .subscribe({
        next: (data) => {
          this.employeeInfoList = data;
          this.isLoading = false;
        },
        error: () => {
          this.isLoading = false;
        },
      });
  }

  // 當用戶觸發查詢輸入變更
  onSearch(value: string): void {
    this.searchChange$.next(value); // 將輸入關鍵字推送到行為流
  }

  // 當用戶選擇某個員工
  onUserSelect(user: EmplidData | null): void {
    this.selectedUser = user; // 更新選中項
    this.selectedUserChange.emit(user); // 通知父元件數據改變
    this.userSelected.emit(user); // 通知父元件執行後續邏輯
  }

  ngOnChanges(changes: SimpleChanges): void {
    // 如果父元件傳入的 selectedUser 發生變化
    if (changes['selectedUser'] && changes['selectedUser'].currentValue) {
      const user = changes['selectedUser'].currentValue;

      // 如果有傳入的值，則自動觸發查詢
      if (user?.emplid) {
        this.onSearch(user.emplid); // 模擬用戶輸入 ID 查詢
      }
    }
  }

  compareFn = (o1: EmplidData, o2: EmplidData): boolean => {
    return o1 && o2 ? o1.emplid === o2.emplid : o1 === o2;
  };
}
