
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

interface HealthResponse {
  status: string;
  message: string;
}

interface CategoryCountResponse {
  totalCategories: number;
}

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit, OnDestroy {

  constructor(private http: HttpClient) {}

  title = 'Welcome to E-Commerce';
  productName = 'Wireless Mouse';
  isOutOfStock = false;
  message = '';
  userName = '';

  apiStatus = '';
  apiMessage = '';
  apiError = '';

  totalCategories = 0;
  categoryError = '';

  ngOnInit(): void {
    console.log('Home component initialized');

    this.message = 'Home component loaded successfully!';

    // Health API
    this.http.get<HealthResponse>(
      'http://localhost:5242/api/health'
    ).subscribe({
      next: (response) => {
        this.apiStatus = response.status;
        this.apiMessage = response.message;
      },
      error: (error) => {
        console.error('API connection failed:', error);
        this.apiError = 'Unable to connect to the API.';
      }
    });

    // Category Count API
    this.http.get<CategoryCountResponse>(
      'http://localhost:5242/api/categories/count'
    ).subscribe({
      next: (response) => {
        this.totalCategories = response.totalCategories;
      },
      error: (error) => {
        console.error('Category API failed:', error);
        this.categoryError = 'Unable to fetch category count.';
      }
    });
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed');
  }

  addToCart(): void {
    this.message = this.productName + ' added to cart successfully!';
  }
}
