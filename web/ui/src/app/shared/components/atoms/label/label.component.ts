import { Component, Input, OnInit } from '@angular/core';

@Component({
  standalone: false,
  selector: 'app-label',
  templateUrl: './label.component.html',
  styleUrls: ['./label.component.scss'],
})
export class LabelComponent implements OnInit {
  @Input() label;
  @Input() value;
  constructor() { }

  ngOnInit(): void { }
}
