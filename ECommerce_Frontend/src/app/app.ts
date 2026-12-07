import { Component } from '@angular/core';
import { Home } from './features/home/home';
import { Header } from './shared/components/header/header';
import { Navbar } from './shared/components/navbar/navbar';
import { RouterOutlet } from '@angular/router';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Header, Navbar, Home, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {

  appName = 'E-Commerce Order Management';

  tagline = 'Your Shopping, Simplified';

  selectedMenu = '';

onMenuSelected(menu: string): void {
  this.selectedMenu = menu;
}
showHome = true;
toggleHome(): void {
  this.showHome = !this.showHome;
}

}