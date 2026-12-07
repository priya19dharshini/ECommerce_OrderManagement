import { Component } from '@angular/core';
import { Home } from './features/home/home';
import { Header } from './shared/components/header/header';
import { Navbar } from './shared/components/navbar/navbar';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Header,Navbar, Home],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}