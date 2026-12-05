import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { extractErrorMessage } from '../../core/http-error';
import { UnitOfMeasure, UNIT_OF_MEASURE_OPTIONS } from '../../core/models/enums';
import { RawMaterialService } from '../../core/services/raw-material.service';

@Component({
  selector: 'app-raw-material-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './raw-material-form.component.html'
})
export class RawMaterialFormComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly rawMaterialService = inject(RawMaterialService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly unitOfMeasureOptions = UNIT_OF_MEASURE_OPTIONS;

  readonly form = this.formBuilder.nonNullable.group({
    partNumber: ['', [Validators.required, Validators.maxLength(50)]],
    description: ['', [Validators.required, Validators.maxLength(200)]],
    onHandQty: [0, [Validators.required, Validators.min(0)]],
    unitOfMeasure: ['EA' as UnitOfMeasure, [Validators.required]]
  });

  readonly isEdit = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);

  private materialId: number | null = null;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (!id) {
      return;
    }

    this.materialId = Number(id);
    this.isEdit.set(true);
    this.loading.set(true);

    this.rawMaterialService.get(this.materialId).subscribe({
      next: (material) => {
        this.form.patchValue({
          partNumber: material.partNumber,
          description: material.description,
          onHandQty: material.onHandQty,
          unitOfMeasure: material.unitOfMeasure
        });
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
      this.isEdit() && this.materialId !== null
        ? this.rawMaterialService.update(this.materialId, request)
        : this.rawMaterialService.create(request);

    action.subscribe({
      next: () => this.router.navigate(['/raw-materials']),
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.saving.set(false);
      }
    });
  }
}
