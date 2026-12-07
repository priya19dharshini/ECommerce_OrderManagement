import { Component, Output, EventEmitter } from '@angular/core';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {

  @Output() menuSelected = new EventEmitter<string>();

  selectMenu(menu: string): void {
    this.menuSelected.emit(menu);
  }
}