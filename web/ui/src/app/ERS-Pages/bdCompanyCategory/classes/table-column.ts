import { TableColumnModel } from 'src/app/shared/models';
import { CompanyInfo } from './data-item';

export const BDInfoTableColumn: TableColumnModel[] = [
  {
    title: 'companyCategory',
    columnKey: 'CompanyCategory',
    columnWidth: '',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.CompanyCategory.localeCompare(b.CompanyCategory),
  },
  {
    title: 'companySap',
    columnKey: 'CompanySap',
    columnWidth: '10%',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.CompanySap.localeCompare(b.CompanySap),
  },
  {
    title: 'company-description',
    columnKey: 'CompanyDesc',
    columnWidth: '20%',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.CompanyDesc.localeCompare(b.CompanyDesc),
  },
  {
    title: 'stwit',
    columnKey: 'Stwit',
    columnWidth: '10%',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.Stwit.localeCompare(b.Stwit),
  },
  {
    title: 'baseCurrency',
    columnKey: 'BaseCurrency',
    columnWidth: '',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.BaseCurrency.localeCompare(b.BaseCurrency),
  },
  {
    title: 'identificationNo',
    columnKey: 'IdentificationNo',
    columnWidth: '',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.IdentificationNo.localeCompare(b.IdentificationNo),
  },
  {
    title: 'incomeTaxRate',
    columnKey: 'IncomeTaxRate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.IncomeTaxRate.toString().localeCompare(b.IncomeTaxRate.toString()),
  },
  {
    title: 'vatrate',
    columnKey: 'Vatrate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.Vatrate.toString().localeCompare(b.Vatrate.toString()),
  },
  {
    title: 'area',
    columnKey: 'Area',
    columnWidth: '',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.Area.localeCompare(b.Area),
  },
  {
    title: 'timeZone',
    columnKey: 'TimeZone',
    columnWidth: '',
    align: 'center',
    sortFn: (a: CompanyInfo, b: CompanyInfo) => a.TimeZone.toString().localeCompare(b.TimeZone.toString()),
  },
];
