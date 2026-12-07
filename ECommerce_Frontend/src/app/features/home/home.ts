import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit, OnDestroy {

  title = 'Welcome to E-Commerce';

  productName = 'Wireless Mouse';

  isOutOfStock = false;

  message = '';

  userName = '';

  ngOnInit(): void {
    console.log('Home component initialized');
    this.message = 'Home component loaded successfully!';
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed');
  }

  addToCart(): void {
    this.message = this.productName + ' added to cart successfully!';
  }
}