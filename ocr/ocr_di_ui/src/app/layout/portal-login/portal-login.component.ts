import { Component, OnInit } from '@angular/core';
import { Subject } from 'rxjs';
import {  MsalService } from '@azure/msal-angular';
@Component({ 

  selector: 'app-portal-login',
  templateUrl: './portal-login.component.html',
  styleUrl: './portal-login.component.less',
  standalone: false
})
export class PortalLoginComponent  implements OnInit {
  private readonly portalUrl!: string
  isLoading: boolean = false;
  isVisible = false;
  private lastLoadTime: number = 0;
  private loadInterval: number = 5000; 
  private readonly _destroying$ = new Subject<void>();
  constructor( 
    private msalService: MsalService,
  ) {
    //this.portalUrl = this.ConfigService.getSpecificConfigure(
     // 'config'
    //).portal.autoLoginUrl;
  }
  ngOnInit(): void {
      setTimeout(() => {
        this.isVisible = true;
      }, 1500); // 1000毫秒等于1秒
  }
  
  canLoad(): boolean {
    const currentTime = Date.now();
    if (currentTime - this.lastLoadTime > this.loadInterval) {
      this.lastLoadTime = currentTime;
      return true;
    }
    return false;
  }


  async login(event:Event): Promise<void> {
    event.preventDefault();
    this.isLoading = true;
    localStorage.removeItem('idToken');
    await this.msalService.loginRedirect();
    //this.isLoading = false;
  }
}