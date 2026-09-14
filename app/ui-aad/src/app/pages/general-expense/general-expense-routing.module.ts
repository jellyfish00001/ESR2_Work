import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { GeneralExpenseComponent } from './general-expense/general-expense.component';

const routes: Routes = [
  {
    path:'',component:GeneralExpenseComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class GeneralExpenseRoutingModule { }
