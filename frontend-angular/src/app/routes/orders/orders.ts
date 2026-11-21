import { ChangeDetectorRef, Component, inject, NgZone, OnInit } from '@angular/core';
import { OrderService, PagedResult, OrderListItem, OrderStatus } from '@shared';
import { debounceTime } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-orders',
  styleUrl: './orders.scss',
  templateUrl: './orders.html',
})
export class Orders implements OnInit {
  private readonly cdr = inject(ChangeDetectorRef);
  private orderService: OrderService = inject(OrderService);
  loading = true;
  result: PagedResult<OrderListItem> | null = null;

  ngOnInit(): void {
    this.orderService.getAll().subscribe({
      next: x => {
        this.result = x;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Get orders error:', err);
        this.loading = false;
      },
    });
  }
}
