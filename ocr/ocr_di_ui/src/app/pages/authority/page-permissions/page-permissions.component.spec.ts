// /* tslint:disable:no-unused-variable */
// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { BrowserModule, By } from '@angular/platform-browser';
// import { Component, DebugElement, forwardRef, NO_ERRORS_SCHEMA } from '@angular/core';
// import { HttpClientTestingModule, HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing'; //angular 最新的写法
// import { ApiService } from 'src/app/shared/service/api.service';// 确保导入你的 ApiService
// import { PagePermissionsComponent } from './page-permissions.component';
// import { HttpClientModule } from '@angular/common/http';
// import { HttpService } from 'src/app/shared/service/http.service';
// import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
// import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
// import { MatomoService } from 'src/app/shared/service/matomoservice/matomo.service';
// import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
// import { PageModalModule } from '../../modals';
// import { TranslateModule, TranslateService } from '@ngx-translate/core';
// import { TableModule } from 'src/app/shared/modules/table/table.module';
// import { of, Subject } from 'rxjs';
// import { NzMessageService } from 'ng-zorro-antd/message';
// @Component({ standalone: false, 

//   selector: 'nz-select',
//   template: `<ng-content></ng-content>`,
//   providers: [{
//       provide: NG_VALUE_ACCESSOR,
//       useExisting: forwardRef(() => MockNzSelectComponent),
//       multi: true
//   }]
// })
// class MockNzSelectComponent implements ControlValueAccessor {
//   private innerValue: any;
//   onChange = (_: any) => {};
//   onTouched = () => {};

//   writeValue(value: any): void {
//       this.innerValue = value;
//   }

//   registerOnChange(fn: any): void {
//       this.onChange = fn;
//   }

//   registerOnTouched(fn: any): void {
//       this.onTouched = fn;
//   }
// }

// class MockApiService {
//   addPage$Json(data: any) {
//     return Promise.resolve({ code: 200 });
//   }
//   updatePage$Json(data: any) {
//     return Promise.resolve({ code: 200 });
//   }
//   deletePage$Json(id: string) {
//     return Promise.resolve({ code: 200 });
//   }
//   initOrgetPage$Json(data?: any) {
//     return Promise.resolve({ code: 200, body: [{ id: '1', pageid: 'page1', permissionstype: 'Test Type', view: 1, add: 0, edit: 0, delete: 0, download: 0 }] });
//   }
//   getAuthority$Json() {
//     return Promise.resolve({ code: 200, body: [{ permissionstype: 'Admin', permissionsvalue: '\*'}]});
//   }
//   initOrgetPageId$Json() {
//     return Promise.resolve({ code: 200, body: [{ page_id: 'page1' }] });
//   }
// }

// describe('PagePermissionsComponent', () => {
//   let component: PagePermissionsComponent;
//   let fixture: ComponentFixture<PagePermissionsComponent>;
//   let httpTestingController: HttpTestingController;
//   let matomoService: jasmine.SpyObj<MatomoService>;
//   let api: MockApiService;
//   let destroy$: Subject<void>;
//   let translate: TranslateService;
//   let message: NzMessageService;
//   let modal: NzModalService;
//   beforeEach(async () => {
//     destroy$ = new Subject<void>();
//     // const ApiServiceSpy = jasmine.createSpyObj('ApiService', ['getAuthority$Json','initOrgetPage$Json','initOrgetPageId$Json',]);
//     const matomoServiceSpy = jasmine.createSpyObj('MatomoService', ['trackPageView']);
//     await TestBed.configureTestingModule({
//       imports: [
//         HttpClientModule,
//         // HttpClientTestingModule,
//         BrowserModule,
//         BrowserAnimationsModule,
//         FormsModule,
//         NzModalModule,
//         PageModalModule,
//         TranslateModule.forRoot(),
//         TableModule,
//       ],
//       declarations: [PagePermissionsComponent,MockNzSelectComponent],
//       providers: [
//         provideHttpClientTesting(), // 使用新的提供方式
//         { provide: ApiService, useClass: MockApiService },
//         // { provide: ApiService, useValue: ApiServiceSpy },
//         { provide: MatomoService, useValue: matomoServiceSpy },
//         TranslateService,
//       ],
//       schemas: [NO_ERRORS_SCHEMA] // 添加这一行
//     }).compileComponents();
//   });

//   beforeEach(() => {
//     fixture = TestBed.createComponent(PagePermissionsComponent);
//     component = fixture.componentInstance;
//     httpTestingController = TestBed.inject(HttpTestingController); // 注入 HttpTestingController
//     // apiService = TestBed.inject(ApiService); // 注入服务
//     translate = TestBed.inject(TranslateService);
//     message = TestBed.inject(NzMessageService);
//     modal = TestBed.inject(NzModalService);
//     api = TestBed.inject(ApiService) as any;
//     fixture.detectChanges();
//   });

//   afterEach(() => {
//     destroy$.next();
//     destroy$.complete();
//   });

//   it('should create', () => {
//     expect(component).toBeTruthy();
//   });

//   it('should translate language when language is changed', () => {
//     spyOn(translate, 'get').and.returnValue(of({
//       title: 'Title',
//       pageid: 'Page ID',
//       pleaseSelect: 'Please Select',
//       addFailureMessage: 'Add Failure Message',
//       pleaseSelectId: 'Please Select ID',
//       required: 'Required',
//       add: 'Add',
//       search: 'Search',
//       failureDelete: 'Failure to Delete',
//       edit: 'Edit',
//       holdfunction: 'Hold Function',
//       view: 'View',
//       delete: 'Delete',
//       download: 'Download',
//       isDelete: 'Are you sure to delete?',
//       confirm: 'Confirm',
//       cancel: 'Cancel',
//       successDelete: 'Successfully deleted'
//     }));
//     component.languageTranslate();
//     expect(translate.get).toHaveBeenCalledWith('authority.AU03');
//   });


//   it('should fetch permission types', async () => {
//     spyOn(api, 'getAuthority$Json').and.callThrough();
//     await component.getPermissionType();
//     expect(api.getAuthority$Json).toHaveBeenCalled();
//     expect(component.permissionTypeArray.length).toBeGreaterThan(0);
//   });

//   it('should fetch page IDs', async () => {
//     spyOn(api, 'initOrgetPageId$Json').and.callThrough();
//     await component.getPageId();
//     expect(api.initOrgetPageId$Json).toHaveBeenCalled();
//     expect(component.pageIdArray.length).toBeGreaterThan(0);
//   });

//   it('should handle modal visibility for add item', () => {
//     component.isVisibleModalValue(true);
//     expect(component.isVisiblePageModal).toBe(true);
//   });

//   it('should handle modal visibility for edit item', () => {
//     component.editModalValue(true);
//     expect(component.editPageModal).toBe(true);
//   });

//   it('should process and bind table data', () => {
//     const data = [{ id: '1', pageid: 'page1', permissionstype: 'Admin', view: 1, add: 0, edit: 0, delete: 0, download: 0 }];
//     component.getTableBindingData(data);
//     expect(component.listOfData.length).toBeGreaterThan(0);
//     expect(component.listOfDataToTable.length).toBeGreaterThan(0);
//   });
// });
