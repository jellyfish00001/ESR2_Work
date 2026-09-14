import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CommonService } from "src/app/shared/service/common.service";
import { WebApiService } from "src/app/shared/service/webapi.service";
import { firstValueFrom } from "rxjs";
import { ERSConstants } from "src/app/common/constant";
import { URLConst } from "src/app/shared/const/url.const";
import { InvoiceFormFieldComponent } from "../invoice-form-field/invoice-form-field.component";
import { validTypesSalesTaxNo } from "../classes/data-item";

@Injectable({
    providedIn: 'root'
})
export class InvoiceValidationService {

    private readonly INVALID_TAX_NUMBERS = ['12868358'];
    //发票添加方式
    public readonly AddMethod_ByUpload = 'byUpload';
    public readonly AddMethod_ByQuery = 'byQuery';

    constructor(
        private message: NzMessageService,
        private translate: TranslateService,
        private commonSrv: CommonService,
        private Service: WebApiService,
    ) { }

    /**
     * 验证发票数据
     * @param formData 表单数据
     * @param formComponent 表单组件实例
     * @param invoiceArea 发票区域
     * @returns 验证结果，true为验证通过
     */
    async validateInvoiceForm(formData: any, formComponent: InvoiceFormFieldComponent, invoiceArea: string): Promise<boolean> {
        // 验证表单有效性
        if (!formComponent.infoForm.valid) {

            Object.keys(formComponent.infoForm.controls).forEach(key => {
                const control = formComponent.infoForm.controls[key];
                if (control.invalid) {
                    console.log(`Invalid field: ${key}, Current Value: ${control.value}`);
                }
            });

            Object.values(formComponent.infoForm.controls).forEach(control => {
                if (control.invalid) {
                    control.markAsDirty();
                    control.updateValueAndValidity({ onlySelf: true });
                }
            });
            this.message.error(this.translate.instant('fill-in-form'));
            return false;
        }

        let invTypeName = formComponent.invTypeList.find(item => item.invTypeCode === formData.invtypecode)?.invType || '';

        if (invoiceArea === ERSConstants.Area.TW) {
            // 检查发票号码格式
            const invoiceNumber = formData.invno;
            const invoiceNumberPattern = /^[a-zA-Z0-9]*$/;
            if (!invoiceNumberPattern.test(invoiceNumber)) {
                this.message.error(this.translate.instant('invalid-invoice-error'));
                return false;
            }

            // 台湾发票号码长度验证
            if (!invTypeName.includes("海關稅單")) {
                // 海关税单例外，其他发票号码必须是10位，發票號碼如果不是必填的也不需要驗證長度
                if ((invoiceNumber ?? '') !== '' && invoiceNumber.length !== 10) {
                    this.message.error(this.commonSrv.FormatString(this.translate.instant('invoice-length-error'), 10));
                    return false;
                }
            }
        }

        //海关税单(TW) 发票金额并不等于不含税金额+税额
        if (invoiceArea !== ERSConstants.Area.TW && !invTypeName.includes("海關稅單")) {
            // 检查金额
            if (formData.oamount == 0) {
                this.message.error(this.translate.instant('amount-zero-error'));
                return false;
            }

            // 检查金额一致性
            const epsilon = 0.001; // 允许的误差范围
            if (Math.abs((formData.taxamount + formData.amount) - formData.oamount) > epsilon) {
                this.message.error(this.translate.instant('amount-taxamount-equal-oamount'));
                return false;
            }
        }

        // 部分台灣收據 賣方稅號/統編 可設定00000000，其餘不可設定
        if (invoiceArea == ERSConstants.Area.TW && formData.salestaxno == '00000000' && !validTypesSalesTaxNo.includes(invTypeName)) {
            this.message.error(this.translate.instant('salesTaxNoCannot00000000'));
            return false;
        }

        // 驗證 賣方稅號/統編 是否為緯創統編
        if (this.INVALID_TAX_NUMBERS.includes(formData.salestaxno)) {
            this.message.error(this.translate.instant('salestaxno-invalid'));
            return false;
        }

        if (formData.isabnormal === 'false') {
            //如果之前是异常发票，现在修改为正常发票，则需要清空异常原因
            formData.abnormalreason = null;
            formData.responsibleparty = null;
        }

        return true;
    }

    /**
     * bd_invoice_type.need_check_rail為Y時檢查,發票號碼前兩碼是否和發票字軌一致
     * **/
    async checkInvoiceRail(formComponent: InvoiceFormFieldComponent, invtypecode: string, area: string, invno: string, invdate: Date): Promise<string> {
        let invTypeName = formComponent.invTypeList.find(item => item.invTypeCode === invtypecode)?.invType || '';
        if (invtypecode == "INV031")
          return null;//折讓單不要調整
        if (area == ERSConstants.Area.TW && (invno ?? '') !== '') {
            try {
                const invtype = invtypecode ?? '';
                const rail = invno.substring(0, 2);
                const year = invdate.getFullYear(); // 取出年份，例如 2025
                const month = invdate.getMonth() + 1; // 取出月份（0-11，需加1變成1-12

                const res = await firstValueFrom(this.Service.doGet(URLConst.CheckInvoiceRail + `?invType=${invtype}&invoiceRail=${rail}&year=${year}&month=${month}`, {}));
                if (res.body?.status === 1) {
                    if (res.body?.data) {
                        //發票字軌存在
                        if (res.body?.data.invoicetype !== invTypeName) {
                            return this.commonSrv.FormatString(
                                this.translate.instant('invtype-mismatch-error'),
                                res.body.data.invoicetype
                            );
                        }
                    }
                } else {
                    //發票字軌不存在，返回錯誤信息
                    return this.commonSrv.FormatString(this.translate.instant('railinvtypeNotExist'), invTypeName, rail, year, month);
                }
            } catch (error) {
                console.error('請求失敗:', error);
                return this.translate.instant('server-error');
            }
        }

        return null;
    }
}
