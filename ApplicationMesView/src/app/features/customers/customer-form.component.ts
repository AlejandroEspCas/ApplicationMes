import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { extractErrorMessage } from '../../core/http-error';
import { CustomerService } from '../../core/services/customer.service';

@Component({
  selector: 'app-customer-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './customer-form.component.html'
})
export class CustomerFormComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly customerService = inject(CustomerService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly form = this.formBuilder.nonNullable.group({
    customerCode: ['', [Validators.required, Validators.maxLength(50)]],
    name: ['', [Validators.required, Validators.maxLength(100)]]
  });

  readonly isEdit = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);

  private customerId: number | null = null;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (!id) {
      return;
    }

    this.customerId = Number(id);
    this.isEdit.set(true);
    this.loading.set(true);

    this.customerService.get(this.customerId).subscribe({
      next: (customer) => {
        this.form.patchValue({ customerCode: customer.customerCode, name: customer.name });
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.loading.set(false);
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.error.set(null);

    const request = this.form.getRawValue();
    const action =
      this.isEdit() && this.customerId !== null
        ? this.customerService.update(this.customerId, request)
        : this.customerService.create(request);

    action.subscribe({
      next: () => this.router.navigate(['/customers']),
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.saving.set(false);
      }
    });
  }
}
