import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { extractErrorMessage } from '../../core/http-error';
import { Customer } from '../../core/models/customer.model';
import {
  Operation,
  OPERATION_OPTIONS,
  WipStatus,
  WIP_STATUS_OPTIONS
} from '../../core/models/enums';
import { CustomerService } from '../../core/services/customer.service';
import { WipService } from '../../core/services/wip.service';

@Component({
  selector: 'app-wip-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './wip-form.component.html'
})
export class WipFormComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly wipService = inject(WipService);
  private readonly customerService = inject(CustomerService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly operationOptions = OPERATION_OPTIONS;
  readonly statusOptions = WIP_STATUS_OPTIONS;

  readonly form = this.formBuilder.nonNullable.group({
    serialNumber: ['', [Validators.required, Validators.maxLength(50)]],
    workOrder: ['', [Validators.required, Validators.maxLength(50)]],
    customerId: [0, [Validators.required, Validators.min(1)]],
    partNumber: ['', [Validators.required, Validators.maxLength(50)]],
    operation: ['Assembly' as Operation, [Validators.required]],
    status: ['In Process' as WipStatus, [Validators.required]]
  });

  readonly customers = signal<Customer[]>([]);
  readonly isEdit = signal(false);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly wipId = signal<number | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    const wipId = id ? Number(id) : null;
    this.wipId.set(wipId);
    this.isEdit.set(wipId !== null);

    const wipRequest = wipId !== null ? this.wipService.get(wipId) : of(null);

    forkJoin({
      customers: this.customerService.getAll(true),
      wip: wipRequest
    }).subscribe({
      next: ({ customers, wip }) => {
        this.customers.set(customers);

        if (wip) {
          this.form.patchValue({
            serialNumber: wip.serialNumber,
            workOrder: wip.workOrder,
            customerId: wip.customerId,
            partNumber: wip.partNumber,
            operation: wip.operation,
            status: wip.status
          });
        }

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
    const wipId = this.wipId();
    const action =
      this.isEdit() && wipId !== null
        ? this.wipService.update(wipId, request)
        : this.wipService.create(request);

    action.subscribe({
      next: () => this.router.navigate(['/wip']),
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.saving.set(false);
      }
    });
  }
}
