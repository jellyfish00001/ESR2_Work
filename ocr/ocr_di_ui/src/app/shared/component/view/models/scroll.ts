// 對表的列進行操作的步驟的列舉
type operateType =
  | 'rate'
  | 'changeFontColor'
  | 'br'
  | 'inputNumber'
  | 'time'
  | 'changeColor'
  | 'image';

/**
 *table 的header配置(TODO:注意: 這個 TheaderItem 不需要寫在headerArray的變量類型裏做聲明,
  只是告訴你在headerArray裏的配置項參數有哪些
  headerArray數組裏的數據直接定義為any,這樣可以解決nzSortFn、nzSortPriority報錯的問題)
 *
 * @interface TheaderItem
 */
export interface TheaderItem {
  operate?: operateType; // 添加一些針對列的特殊操作，例如換行展示、星星評論、改變字體顔色
  title: string;
  compare?: Function;
  priority?: number | boolean;
  nzXs?: string; // 配置手機屏單個卡片内容的寬度，例如: '12', '24'
}

export interface OperationalBehavior {
  operationalTag: string;
  operationalTitle: string;
}

export interface NzScroll {
  x: string;
  y: string;
}
