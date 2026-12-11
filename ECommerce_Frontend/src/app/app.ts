
import { Component, OnInit } from '@angular/core';
import {
  Router,
  RouterOutlet,
  NavigationEnd
} from '@angular/router';

import { filter } from 'rxjs';

import { Header } from './shared/components/header/header';
import { Navbar } from './shared/components/navbar/navbar';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Header, Navbar, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {

  appName = 'E-Commerce Order Management';

  tagline = 'Your Shopping, Simplified';

  selectedMenu = '';

  isAuthPage = false;

  constructor(private router: Router) {}

  ngOnInit(): void {

    this.updateLayout(this.router.url);

    this.router.events
      .pipe(
        filter(event => event instanceof NavigationEnd)
      )
      .subscribe(event => {
        const navigation = event as NavigationEnd;
        this.updateLayout(navigation.urlAfterRedirects);
      });
  }

  updateLayout(url: string): void {
    this.isAuthPage =
      url.startsWith('/register') ||
      url.startsWith('/login');
  }

  onMenuSelected(menu: string): void {
    this.selectedMenu = menu;
  }
}
