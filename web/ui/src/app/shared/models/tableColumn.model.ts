import { TemplateRef } from "@angular/core";

export interface TableColumnModel {
  /**
   * 栏位名
   *
   * @type {string}
   * @memberof TableColumnModel
   */
  title: string;
  /**
   * 栏位排序的 key
   *
   * @type {string}
   * @memberof TableColumnModel
   */
  columnKey: string;
  /**
   * 栏位宽度
   *
   * @type {string}
   * @memberof TableColumnModel
   */
  columnWidth: string;
  /**
   * 设置列内容的对齐方式
   *
   * @type {("left" | "right" | "center")}
   * @memberof TableColumnModel
   */
  align: "left" | "right" | "center";
  /**
   * 排序函数
   *
   * @param {*} a
   * @param {*} b
   * @return {*}  {(number | string | boolean)}
   * @memberof TableColumnModel
   */
  sortFn?(a, b): number | string | boolean;

  /**
   * 自定义渲染模板
   * 可用于特殊栏位，例如 switch 栏位
   *
   * @type {TemplateRef<any>}
   * @memberof TableColumnModel
   */
  renderTemplate?: TemplateRef<any>;
  
  /**
   * 所屬自訂模組代碼 (例如 A01 ~ A08)
   */
  module?: string;

  /**
   * 格式化函数
   * 用于格式化每个栏位显示的内容
   */
  formatter?: (value: any, data?: any) => string;

  /**
   * 格式化函数 (備用)
   */
  formatterTW?: (value: any, data?: any) => string;

  /**
   * 過濾截選
   */
  nzFilters?: Array<{ text: string; value: string }>; // 添加 nzFilters
  nzFilterFn?: (value: string | string[], item: any) => boolean; // 添加 nzFilterFn
  filterMultiple?: boolean; // 可選，控制單選或多選

  /**
   * 是否在 UI 表格中隱藏（資料仍保留，API/下載時會帶出）
   */
  hiddenInUI?: boolean;

  /**
   * 是否在「編輯」彈出視窗內隱藏（僅隱藏顯示，資料仍保留並會傳至後端）
   */
  hiddenInEditModal?: boolean;

  /**
   *
   * 是否显示过滤功能
   */
  customFilter?: boolean;
}
