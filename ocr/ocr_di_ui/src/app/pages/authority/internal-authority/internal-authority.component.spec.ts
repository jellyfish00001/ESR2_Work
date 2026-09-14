// /* tslint:disable:no-unused-variable */
// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { BrowserModule, By } from '@angular/platform-browser';
// import { DebugElement } from '@angular/core';
// import { HttpClientTestingModule, HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing'; //angular 最新的写法
// import { ApiService } from 'src/app/shared/service/api.service';// 确保导入你的 ApiService
// import { HttpService } from 'src/app/shared/service/http.service';
// import { InternalAuthorityComponent } from './internal-authority.component';
// import { HttpClientModule } from '@angular/common/http';
// import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
// import { FormsModule } from '@angular/forms';
// import { TranslateModule } from '@ngx-translate/core';
// import { NzModalModule } from 'ng-zorro-antd/modal';
// import { MatomoService } from 'src/app/shared/service/matomoservice/matomo.service';
// import { BaseModalModule } from '../../modals';
// import { CardModule } from 'src/app/shared/modules/card/card.module';
// import { TableModule } from 'src/app/shared/modules/table/table.module';

// describe('InternalAuthorityComponent', () => {
//   let component: InternalAuthorityComponent;
//   let fixture: ComponentFixture<InternalAuthorityComponent>;
//   let httpTestingController: HttpTestingController;
//   let matomoService: jasmine.SpyObj<MatomoService>;


//   beforeEach(async () => {
//     const matomoServiceSpy = jasmine.createSpyObj('MatomoService', ['trackPageView']);
//     await TestBed.configureTestingModule({
//       imports: [
//         HttpClientModule,
//         // HttpClientTestingModule,
//         BrowserModule,
//         BrowserAnimationsModule,
//         FormsModule,
//         TranslateModule.forRoot(),
//         NzModalModule,
//         BaseModalModule,
//         CardModule,
//         TableModule
//       ],
//       declarations: [InternalAuthorityComponent],
//       providers: [
//         provideHttpClientTesting(), // 使用新的提供方式
//         { provide: ApiService, useValue: {} },
//         { provide: HttpService, useValue: {} },
//         { provide: MatomoService, useValue: matomoServiceSpy },
//       ],
//     }).compileComponents();
//   });

//   beforeEach(() => {
//     fixture = TestBed.createComponent(InternalAuthorityComponent);
//     component = fixture.componentInstance;
//     httpTestingController = TestBed.inject(HttpTestingController); // 注入 HttpTestingController
//     // apiService = TestBed.inject(ApiService); // 注入服务
//     fixture.detectChanges();
//   });

//   it('should create', () => {
//     expect(component).toBeTruthy();
//   });
// });
// function async(arg0: () => void): jasmine.ImplementationCallback {
//   throw new Error('Function not implemented.');
// }

