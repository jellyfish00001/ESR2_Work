import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';

@Component({
  selector: 'app-signature',
  templateUrl: './signature.component.html',
  styleUrls: ['./signature.component.css']
})
export class SignatureComponent implements OnInit {
  current = 1; //步骤数
  @Input() isModal: boolean = false;
  @Input() stepsData: any;
  @Output() cancel = new EventEmitter<void>();

  // steps: { status: StepStatusEnum, title: string, description: string }[] = [
  //   {
  //     status: StepStatusEnum.FINISH, //A
  //     title: 'Finished',
  //     description: 'First-description'
  //   },
  //   {
  //     status: StepStatusEnum.PROCESS,
  //     title: 'In Progress',
  //     description: 'Second-description'
  //   },
  //   {
  //     status: StepStatusEnum.WAIT,
  //     title: 'In Progress',
  //     description: 'Last-description'
  //   },
  //   {
  //     status: StepStatusEnum.ERROR,
  //     title: 'Error',
  //     description: 'Last-description'
  //   }
  // ]
  constructor() { }

  ngOnInit() {
  }
  onClose() {
    this.cancel.emit();
  }
}
