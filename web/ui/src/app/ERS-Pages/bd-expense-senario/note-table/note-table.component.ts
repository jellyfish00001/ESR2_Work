import { Component, Input, OnInit } from '@angular/core';

@Component({
  standalone: false,
  selector: 'senario-note-table',
  templateUrl: './note-table.component.html',
})
export class SenarioNoteTableTemplateComponent implements OnInit {
  @Input() curr: any;
  @Input() extraModeTips: any = {};

  constructor(
  ) { }

  ngOnInit(): void {
  }
}
