import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { extractErrorMessage } from '../../core/http-error';
import { Customer } from '../../core/models/customer.model';
import { CustomerService } from '../../core/services/customer.service';

@Component({
  selector: 'app-customer-list',
  imports: [RouterLink, DatePipe],
  templateUrl: './customer-list.component.html'
})
export class CustomerListComponent implements OnInit {
  private readonly customerService = inject(CustomerService);

  readonly customers = signal<Customer[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);
  readonly busyId = signal<number | null>(null);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.customerService.getAll(true).subscribe({
      next: (customers) => {
        this.customers.set(customers);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.loading.set(false);
      }
    });
  }

  toggleEnabled(customer: Customer): void {
    this.busyId.set(customer.id);
    this.error.set(null);
    this.success.set(null);

    this.customerService.setEnabled(customer.id, !customer.enabled).subscribe({
      next: (updated) => {
        this.customers.update((list) =>
          list.map((item) => (item.id === updated.id ? updated : item))
        );
        this.success.set(
          `Customer '${updated.name}' ${updated.enabled ? 'enabled' : 'disabled'}.`
        );
        this.busyId.set(null);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.busyId.set(null);
      }
    });
  }

  remove(customer: Customer): void {
    if (!window.confirm(`Disable customer '${customer.name}'?`)) {
      return;
    }

    this.busyId.set(customer.id);
    this.error.set(null);
    this.success.set(null);

    this.customerService.delete(customer.id).subscribe({
      next: () => {
        this.success.set(`Customer '${customer.name}' disabled.`);
        this.busyId.set(null);
        this.load();
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.busyId.set(null);
      }
    });
  }
}
