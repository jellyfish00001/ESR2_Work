import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class RequestProgressService {
  loadingStatus$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  constructor() { }
  setLoadingStatus(spinnerOn:boolean) {
    this.loadingStatus$.next(spinnerOn);
  }
}
