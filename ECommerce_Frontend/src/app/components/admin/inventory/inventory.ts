
import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { InventoryService } from '../../../services/inventory.service';
import {
  Inventory,
  StockAdjustment
} from '../../../models/inventory.model';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css'
})
export class InventoryComponent implements OnInit {

  inventory = signal<Inventory[]>([]);
  loading = signal(false);

  errorMessage = signal('');
  successMessage = signal('');

  searchTerm = signal('');

  selectedProductId = signal<number | null>(null);

  operation: 'Add' | 'Reduce' | 'Set' = 'Add';
  quantity = 0;

  totalStock = computed(() =>
    this.inventory().reduce(
      (total, item) => total + item.availableStock,
      0
    )
  );

  lowStockCount = computed(() =>
    this.inventory().filter(
      item => item.availableStock <= item.reorderLevel
    ).length
  );

  inStockCount = computed(() =>
    this.inventory().filter(
      item => item.availableStock > item.reorderLevel
    ).length
  );

  filteredInventory = computed(() => {
    const search = this.searchTerm().toLowerCase().trim();

    return this.inventory().filter(item =>
      item.productName.toLowerCase().includes(search) ||
      item.productId.toString().includes(search)
    );
  });

  selectedProduct = computed(() =>
    this.inventory().find(
      item => item.productId === this.selectedProductId()
    ) ?? null
  );

  constructor(private inventoryService: InventoryService) {}

  ngOnInit(): void {
    this.loadInventory();
  }

  loadInventory(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.inventoryService.getAll().subscribe({
      next: data => {
        this.inventory.set(data);
        this.loading.set(false);
      },
      error: error => {
        console.error('Inventory loading error:', error);
        this.errorMessage.set('Unable to load inventory. Please try again.');
        this.loading.set(false);
      }
    });
  }

  selectProduct(productId: number): void {
    this.selectedProductId.set(productId);
    this.operation = 'Add';
    this.quantity = 0;
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  closeAdjustment(): void {
    this.selectedProductId.set(null);
    this.quantity = 0;
    this.errorMessage.set('');
  }

  adjustStock(): void {
    const productId = this.selectedProductId();

    if (productId === null) {
      this.errorMessage.set('Please select a product.');
      return;
    }

    if (!Number.isInteger(this.quantity) || this.quantity < 0) {
      this.errorMessage.set('Enter a valid non-negative quantity.');
      return;
    }

    if (this.operation !== 'Set' && this.quantity === 0) {
      this.errorMessage.set(
        'Add and Reduce quantities must be greater than zero.'
      );
      return;
    }

    const request: StockAdjustment = {
      operation: this.operation,
      quantity: this.quantity
    };

    this.loading.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.inventoryService.adjustStock(productId, request).subscribe({
      next: updatedInventory => {
        this.inventory.update(items =>
          items.map(item =>
            item.productId === productId
              ? updatedInventory
              : item
          )
        );

        this.successMessage.set('Inventory updated successfully.');
        this.loading.set(false);
        this.quantity = 0;
      },
      error: error => {
        console.error('Stock adjustment error:', error);

        this.errorMessage.set(
          typeof error.error === 'string'
            ? error.error
            : error.error?.message || 'Unable to update stock.'
        );

        this.loading.set(false);
      }
    });
  }
}
