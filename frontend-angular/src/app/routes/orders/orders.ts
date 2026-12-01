import { ChangeDetectorRef, Component, inject, NgZone, OnInit } from '@angular/core';
import { OrderService, PagedResult, OrderListItem, OrderStatus } from '@shared';
import { MtxGridColumn, MtxGridModule, MtxGrid } from '@ng-matero/extensions/grid';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';

@Component({
  imports: [MtxGrid],
  selector: 'app-orders',
  styleUrl: './orders.scss',
  templateUrl: './orders.html',
})
export class Orders implements OnInit {
  private readonly cdr = inject(ChangeDetectorRef);
  private orderService: OrderService = inject(OrderService);
  loading = true;
  result: PagedResult<OrderListItem> | null = null;

  query = {
    search: '',
    page: 1,
    pageSize: 10,
    status: OrderStatus.None,
    sortBy: 'createdAt',
    sortDirection: 'desc',
  };

  columns: MtxGridColumn[] = [
    {
      header: 'Order Number',
      field: 'orderNumber',
      sortable: true,
      minWidth: 130,
    },
    {
      header: 'Customer Name',
      field: 'customerName',
      sortable: true,
      minWidth: 180,
    },
    {
      header: 'Created At',
      field: 'createdAt',
      sortable: true,
      type: 'date',
      typeParameter: {
        format: 'dd.MM.yyyy HH:mm',
      },
      minWidth: 150,
    },
    {
      header: 'Status',
      field: 'status',
      sortable: true,
      type: 'tag',
      tag: {
        [OrderStatus.None]: { text: 'None', color: '' },
        [OrderStatus.New]: { text: 'New', color: 'blue-600' },
        [OrderStatus.Confirmed]: { text: 'Confirmed', color: 'cyan-600' },
        [OrderStatus.Processing]: { text: 'Processing', color: 'orange-600' },
        [OrderStatus.Completed]: { text: 'Completed', color: 'green-600' },
        [OrderStatus.Cancelled]: { text: 'Cancelled', color: 'red-600' },
      },
      minWidth: 130,
    },
    {
      header: 'Quantity',
      field: 'itemsCount',
      type: 'number',
      minWidth: 100,
    },
    {
      header: 'Total Amount',
      field: 'totalAmount',
      sortable: true,
      type: 'currency',
      typeParameter: {
        currencyCode: 'PLN',
        display: 'symbol',
        digitsInfo: '1.2-2',
      },
      minWidth: 140,
    },
    {
      header: '',
      field: 'operation',
      minWidth: 110,
      width: '110px',
      pinned: 'right',
      type: 'button',
      buttons: [
        {
          type: 'icon',
          icon: 'visibility',
          tooltip: 'Szczegóły',
          click: (record: OrderListItem) => this.viewDetails(record),
        },
        {
          type: 'icon',
          icon: 'delete',
          color: 'warn',
          tooltip: 'Usuń',
          click: (record: OrderListItem) => this.deleteOrder(record),
        },
      ],
    },
  ];

  onPageChange(e: PageEvent): void {
    this.query.page = e.pageIndex + 1;
    this.query.pageSize = e.pageSize;
    this.getOrders();
  }

  onSortChange(e: Sort): void {
    this.query.sortBy = e.active;
    this.query.sortDirection = e.direction || 'asc';
    this.getOrders();
  }

  viewDetails(order: OrderListItem): void {
    console.log('Podgląd zamówienia ID:', order.id);
  }

  deleteOrder(order: OrderListItem): void {
    console.log('Usuwanie zamówienia:', order.orderNumber);
  }

  getOrders(): void {
    this.orderService
      .getAll(this.query.search, this.query.status, this.query.page, this.query.pageSize)
      .subscribe({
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

  ngOnInit(): void {
    this.getOrders();
  }
}
