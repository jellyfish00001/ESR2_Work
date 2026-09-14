import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class InvoiceDataService {
  private _invoiceAreaSubject = new BehaviorSubject<string>('');

  get invoiceArea$(): Observable<string> {
    return this._invoiceAreaSubject.asObservable();
  }

  setInvoiceArea(area: string) {
    this._invoiceAreaSubject.next(area);
  }

  private _expenseSenarioSubject = new BehaviorSubject<string>('');

  get expenseSenario$(): Observable<any> {
    return this._expenseSenarioSubject.asObservable();
  }

  setExpenseSenario(area: any) {
    this._expenseSenarioSubject.next(area);
  }

  private _addMethodSubject = new BehaviorSubject<string>('');

  get addMethod$(): Observable<string> {
    return this._addMethodSubject.asObservable();
  }

  setAddMethod(area: string) {
    this._addMethodSubject.next(area);
  }
}
