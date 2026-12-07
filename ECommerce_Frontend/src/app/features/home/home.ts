
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {

  // 1. Interpolation
  title = 'Welcome to E-Commerce';
  productName = 'Wireless Mouse';

  // 2. Property Binding
  isOutOfStock = false;

  // 3. Event Binding
  message = '';

  addToCart(): void {
    this.message = this.productName + ' added to cart successfully!';
  }

  // 4. Two-Way Binding
  userName = '';
}
