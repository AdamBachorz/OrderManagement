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
      formatter: (row: OrderListItem) => {
        return `${row.totalAmount.toFixed(2).replace('.', ',')} PLN`;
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

  getStatusInfo(status: OrderStatus | string): { text: string; bg: string; color: string } {
    switch (status) {
      case OrderStatus.New:
      case 'New':
        return { text: 'New', bg: '#e3f2fd', color: '#1565c0' };
      case OrderStatus.Confirmed:
      case 'Confirmed':
        return { text: 'Confirmed', bg: '#e0f7fa', color: '#00838f' };
      case OrderStatus.Processing:
      case 'Processing':
        return { text: 'Processing', bg: '#fff3e0', color: '#ef6c00' };
      case OrderStatus.Completed:
      case 'Completed':
        return { text: 'Completed', bg: '#e8f5e9', color: '#2e7d32' };
      case OrderStatus.Cancelled:
      case 'Cancelled':
        return { text: 'Cancelled', bg: '#ffebee', color: '#c62828' };
      default:
        return { text: 'None', bg: '#f5f5f5', color: '#616161' };
    }
  }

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
