import { Component, Input } from '@angular/core';

@Component({ standalone: false, 

  selector: 'app-edit',
  templateUrl: './edit.component.html',
  styleUrl: './edit.component.less'
})
export class EditComponent {
@Input() isVisibleModal: boolean = false;
}
