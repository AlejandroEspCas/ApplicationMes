import { DecimalPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { extractErrorMessage } from '../../core/http-error';
import { RawMaterial } from '../../core/models/raw-material.model';
import { WipMaterial } from '../../core/models/wip-material.model';
import { Wip } from '../../core/models/wip.model';
import { RawMaterialService } from '../../core/services/raw-material.service';
import { WipService } from '../../core/services/wip.service';

@Component({
  selector: 'app-wip-materials',
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe],
  templateUrl: './wip-materials.component.html'
})
export class WipMaterialsComponent implements OnInit {
  private readonly wipService = inject(WipService);
  private readonly rawMaterialService = inject(RawMaterialService);
  private readonly route = inject(ActivatedRoute);
  private readonly formBuilder = inject(FormBuilder);

  readonly form = this.formBuilder.nonNullable.group({
    rawMaterialId: [0, [Validators.required, Validators.min(1)]],
    quantityUsed: [1, [Validators.required, Validators.min(0.01)]]
  });

  readonly selectedMaterialId = toSignal(this.form.controls.rawMaterialId.valueChanges, {
    initialValue: 0
  });

  readonly wip = signal<Wip | null>(null);
  readonly materials = signal<WipMaterial[]>([]);
  readonly rawMaterials = signal<RawMaterial[]>([]);
  readonly loading = signal(true);
  readonly assigning = signal(false);
  readonly removingId = signal<number | null>(null);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);

  readonly selectedMaterial = computed(
    () => this.rawMaterials().find((material) => material.id === this.selectedMaterialId()) ?? null
  );

  private wipId = 0;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id) {
      this.error.set('Invalid WIP id.');
      this.loading.set(false);
      return;
    }

    this.wipId = id;
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    forkJoin({
      wip: this.wipService.get(this.wipId),
      materials: this.wipService.getMaterials(this.wipId),
      rawMaterials: this.rawMaterialService.getAll(false)
    }).subscribe({
      next: ({ wip, materials, rawMaterials }) => {
        this.wip.set(wip);
        this.materials.set(materials);
        this.rawMaterials.set(rawMaterials);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.loading.set(false);
      }
    });
  }

  reloadStockAndAssignments(): void {
    forkJoin({
      materials: this.wipService.getMaterials(this.wipId),
      rawMaterials: this.rawMaterialService.getAll(false)
    }).subscribe({
      next: ({ materials, rawMaterials }) => {
        this.materials.set(materials);
        this.rawMaterials.set(rawMaterials);
      },
      error: (error: unknown) => this.error.set(extractErrorMessage(error))
    });
  }

  assign(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const material = this.selectedMaterial();
    const quantityUsed = this.form.controls.quantityUsed.value;

    if (!material) {
      this.error.set('Select a raw material first.');
      return;
    }

    if (quantityUsed <= 0) {
      this.error.set('Quantity used must be greater than zero.');
      return;
    }

    if (quantityUsed > material.onHandQty) {
      this.error.set(
        `Insufficient inventory for '${material.partNumber}'. Available: ${material.onHandQty} ${material.unitOfMeasure}.`
      );
      return;
    }

    this.assigning.set(true);
    this.error.set(null);
    this.success.set(null);

    this.wipService
      .assignMaterial(this.wipId, { rawMaterialId: material.id, quantityUsed })
      .subscribe({
        next: () => {
          this.success.set(
            `Assigned ${quantityUsed} ${material.unitOfMeasure} of '${material.partNumber}'.`
          );
          this.form.reset({ rawMaterialId: 0, quantityUsed: 1 });
          this.assigning.set(false);
          this.reloadStockAndAssignments();
        },
        error: (error: unknown) => {
          this.error.set(extractErrorMessage(error));
          this.assigning.set(false);
        }
      });
  }

  remove(assignment: WipMaterial): void {
    if (
      !window.confirm(
        `Remove '${assignment.partNumber}' and return ${assignment.quantityUsed} ${assignment.unitOfMeasure} to stock?`
      )
    ) {
      return;
    }

    this.removingId.set(assignment.id);
    this.error.set(null);
    this.success.set(null);

    this.wipService.removeMaterial(this.wipId, assignment.id).subscribe({
      next: () => {
        this.success.set(`Removed '${assignment.partNumber}' and restored inventory.`);
        this.removingId.set(null);
        this.reloadStockAndAssignments();
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.removingId.set(null);
      }
    });
  }
}
