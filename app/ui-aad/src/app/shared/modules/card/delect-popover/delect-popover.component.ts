import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';

@Component({
  selector: 'app-delect-popover',
  templateUrl: './delect-popover.component.html',
  styleUrls: ['./delect-popover.component.css']
})
export class DelectPopoverComponent implements OnInit {
  @Input() showOverlay: boolean = false;
  @Output() cancel = new EventEmitter<void>();
  @Output() confirm = new EventEmitter<void>();
  constructor() { }

  ngOnInit() {
    this.preloadImage('assets/icons/vector.png');
  }
  preloadImage(url: string) {
    const img = new Image();
    img.src = url;
  }

  cancelDelete() {
    this.cancel.emit();
  }

  confirmDelete() {
    this.confirm.emit();
  }
}
