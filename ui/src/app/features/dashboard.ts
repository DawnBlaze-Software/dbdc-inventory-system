import { Component, inject, OnInit, signal } from '@angular/core';
import { InventoryService } from '../core/services/inventory.service';
import { ProductService } from '../core/services/product.service';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class DashboardComponent implements OnInit {
  private inventoryService = inject(InventoryService);
  private productService = inject(ProductService);

  totalProducts = signal(0);
  lowStockCount = signal(0);
  totalStockItems = signal(0);

  ngOnInit() {
    this.productService.getAll({ pageSize: 1 }).subscribe(r => this.totalProducts.set(r.totalCount));
    this.inventoryService.getAllStock().subscribe(items => this.totalStockItems.set(items.length));
    this.inventoryService.getLowStock().subscribe(items => this.lowStockCount.set(items.length));
  }
}
