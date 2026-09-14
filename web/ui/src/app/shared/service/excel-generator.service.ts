import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import * as ExcelJS from 'exceljs';
import * as FileSaver from 'file-saver';
import { EXCEL_MIME_XLSX } from 'src/app/shared/utils/excel.util';

@Injectable({
  providedIn: 'root'
})
export class ExcelGeneratorService {
  private templateCache: Map<string, { blob: Blob, timestamp: number }> = new Map();
  private readonly CACHE_EXPIRY_MS = 5 * 60 * 1000;

  constructor(private translate: TranslateService) {}

  private buildCacheKey(type: string, options?: { isMX?: boolean }): string {
    const lang = this.translate.currentLang || 'default';
    const area = options?.isMX ? 'mx' : 'std';
    return `${type}_${lang}_${area}`;
  }

  /**
   * 以欄位定義與範例列建立模板 Blob
   */
  private async buildSheet(
    columns: Partial<ExcelJS.Column>[],
    sampleRows: Record<string, unknown>[]
  ): Promise<Blob> {
    const workbook = new ExcelJS.Workbook();
    const worksheet = workbook.addWorksheet('Sheet1');
    worksheet.columns = columns as ExcelJS.Column[];
    worksheet.getRow(1).font = { name: '新細明體', size: 12 };
    worksheet.getRow(1).alignment = { vertical: 'middle', horizontal: 'center' };
    for (const row of sampleRows) {
      worksheet.addRow(row);
    }
    const buffer = await workbook.xlsx.writeBuffer();
    return new Blob([buffer], { type: EXCEL_MIME_XLSX });
  }

  private mxColumns(): Partial<ExcelJS.Column>[] {
    return [
      { header: this.translate.instant('tax-amount'), key: 'taxexpense', width: 15 },
      { header: this.translate.instant('invoice-no'), key: 'invoice', width: 18 },
      { header: this.translate.instant('retention-iva'), key: 'retentionIVA', width: 15 },
      { header: this.translate.instant('retention-isr'), key: 'retentionISR', width: 15 },
    ];
  }

  private mxSample(isMX?: boolean, invoiceNo?: string): Record<string, unknown> {
    if (!isMX) {
      return {};
    }
    return {
      taxexpense: 0,
      invoice: invoiceNo || 'INV-000001',
      retentionIVA: 0,
      retentionISR: 0,
    };
  }

  /**
   * 生成默认报销模板
   */
  async generateDefaultTemplate(options?: { isMX?: boolean }): Promise<Blob> {
    const baseColumns: Partial<ExcelJS.Column>[] = [
      { header: this.translate.instant('date-of-expense'), key: 'feeDate', width: 15 },
      { header: this.translate.instant('col.expense-attribution-department'), key: 'attribDept', width: 20 },
      { header: this.translate.instant('col.currency'), key: 'curr', width: 10 },
      { header: this.translate.instant('col.applied-amount'), key: 'appliedAmount', width: 15 },
      { header: this.translate.instant('digest'), key: 'digest', width: 30 },
      { header: this.translate.instant('receiver-emplid'), key: 'payeeId', width: 15 },
      { header: this.translate.instant('invoice-no'), key: 'invoiceNo', width: 15 }
    ];
    if (options?.isMX) {
      baseColumns.push(...this.mxColumns());
    }
    return this.buildSheet(baseColumns, [
      {
        feeDate: '2025-09-05',
        attribDept: 'MLH800',
        curr: 'RMB',
        appliedAmount: 500,
        digest: this.translate.instant('Mealexpenses1'),
        payeeId: 'K2402013xx',
        ...this.mxSample(options?.isMX, 'INV-000001'),
      },
      {
        feeDate: '2025-09-06',
        attribDept: 'MLH800',
        curr: 'RMB',
        appliedAmount: 300,
        digest: this.translate.instant('Mealexpenses2'),
        payeeId: 'K2402013xx',
        ...this.mxSample(options?.isMX, 'INV-000002'),
      },
    ]);
  }

  /**
   * 生成 overtimeMeal 加班误餐费报销模板
   */
  async generateOvertimeMealTemplate(options?: { isMX?: boolean }): Promise<Blob> {
    const baseColumns: Partial<ExcelJS.Column>[] = [
      { header: this.translate.instant('col.expense-attribution-department'), key: 'attribDept', width: 20 },
      { header: this.translate.instant('city-on-business'), key: 'cityOnBusiness', width: 15 },
      { header: this.translate.instant('date-of-expense'), key: 'feeDate', width: 15 },
      { header: this.translate.instant('start-time'), key: 'startingTime', width: 10 },
      { header: this.translate.instant('back-time'), key: 'backTime', width: 10 },
      { header: this.translate.instant('digest'), key: 'digest', width: 30 },
      { header: this.translate.instant('receiver-emplid'), key: 'payeeId', width: 15 },
      { header: this.translate.instant('invoice-no'), key: 'invoiceNo', width: 15 }
    ];
    if (options?.isMX) {
      baseColumns.push(...this.mxColumns());
    }
    return this.buildSheet(baseColumns, [
      {
        attribDept: 'MLH800',
        cityOnBusiness: 'Shanghai',
        feeDate: '2025-09-05',
        startingTime: '18:00',
        backTime: '20:00',
        digest: '公出上海誤餐費',
        payeeId: 'K2402013xx',
        ...this.mxSample(options?.isMX, 'INV-000001'),
      },
    ]);
  }

  /**
   * 生成 drive 报销模板
   */
  async generateDriveTemplate(options?: { isMX?: boolean }): Promise<Blob> {
    const baseColumns: Partial<ExcelJS.Column>[] = [
      { header: this.translate.instant('col.expense-attribution-department'), key: 'attribDept', width: 20 },
      { header: this.translate.instant('starting-place'), key: 'startingPlace', width: 25 },
      { header: this.translate.instant('date-of-expense'), key: 'feeDate', width: 15 },
      { header: this.translate.instant('vehicle-type'), key: 'carType', width: 15 },
      { header: this.translate.instant('kil'), key: 'kil', width: 10 },
      { header: this.translate.instant('digest'), key: 'digest', width: 30 },
      { header: this.translate.instant('receiver-emplid'), key: 'payeeId', width: 15 },
      { header: this.translate.instant('invoice-no'), key: 'invoiceNo', width: 15 }
    ];
    if (options?.isMX) {
      baseColumns.push(
        { header: this.translate.instant('tax-expense'), key: 'taxexpense', width: 15 },
        { header: this.translate.instant('invoice-number'), key: 'invoice', width: 18 },
        { header: this.translate.instant('retention-iva'), key: 'retentionIVA', width: 15 },
        { header: this.translate.instant('retention-isr'), key: 'retentionISR', width: 15 },
      );
    }
    return this.buildSheet(baseColumns, [
      {
        attribDept: 'MLH800',
        startingPlace: 'KunShan',
        feeDate: '2025-09-05',
        carType: '摩托车',
        kil: 10,
        digest: '机场',
        payeeId: 'K2402013xx',
        ...this.mxSample(options?.isMX, 'INV-000001'),
      },
      {
        attribDept: 'MLH800',
        startingPlace: 'shanghai',
        feeDate: '2025-09-06',
        carType: '燃油汽车',
        kil: 50,
        digest: '客户拜访',
        payeeId: 'K2402013xx',
        ...this.mxSample(options?.isMX, 'INV-000002'),
      },
    ]);
  }

  /**
   * 根据类型获取对应的模板
   */
  async getTemplateByType(type: string, options?: { isMX?: boolean }): Promise<Blob> {
    const cacheKey = this.buildCacheKey(type, options);
    const cachedItem = this.templateCache.get(cacheKey);

    if (cachedItem && (Date.now() - cachedItem.timestamp < this.CACHE_EXPIRY_MS)) {
      return cachedItem.blob;
    }

    let blob: Blob;
    switch (type) {
      case 'default':
        blob = await this.generateDefaultTemplate(options);
        break;
      case 'overtimeMeal':
        blob = await this.generateOvertimeMealTemplate(options);
        break;
      case 'drive':
        blob = await this.generateDriveTemplate(options);
        break;
      default:
        blob = await this.generateDefaultTemplate(options);
    }

    this.templateCache.set(cacheKey, { blob, timestamp: Date.now() });
    return blob;
  }

  /**
   * 下载Excel模板
   */
  async downloadTemplate(type: string, fileName: string, options?: { isMX?: boolean }): Promise<void> {
    try {
      const blob = await this.getTemplateByType(type, options);
      const finalFileName = fileName.endsWith('.xlsx') ? fileName : fileName + '.xlsx';
      FileSaver.saveAs(blob, finalFileName);
    } catch (error) {
      throw new Error(`Failed to generate ${type} template: ${error.message}`);
    }
  }
}
