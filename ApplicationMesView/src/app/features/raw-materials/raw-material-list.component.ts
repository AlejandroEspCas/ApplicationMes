import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { extractErrorMessage } from '../../core/http-error';
import { RawMaterial } from '../../core/models/raw-material.model';
import { RawMaterialService } from '../../core/services/raw-material.service';

@Component({
  selector: 'app-raw-material-list',
  imports: [RouterLink, DatePipe, DecimalPipe],
  templateUrl: './raw-material-list.component.html'
})
export class RawMaterialListComponent implements OnInit {
  private readonly rawMaterialService = inject(RawMaterialService);

  readonly materials = signal<RawMaterial[]>([]);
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

    this.rawMaterialService.getAll(true).subscribe({
      next: (materials) => {
        this.materials.set(materials);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.loading.set(false);
      }
    });
  }

  toggleEnabled(material: RawMaterial): void {
    this.busyId.set(material.id);
    this.error.set(null);
    this.success.set(null);

    this.rawMaterialService.setEnabled(material.id, !material.enabled).subscribe({
      next: (updated) => {
        this.materials.update((list) =>
          list.map((item) => (item.id === updated.id ? updated : item))
        );
        this.success.set(
          `Raw material '${updated.partNumber}' ${updated.enabled ? 'enabled' : 'disabled'}.`
        );
        this.busyId.set(null);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.busyId.set(null);
      }
    });
  }

  remove(material: RawMaterial): void {
    if (!window.confirm(`Disable raw material '${material.partNumber}'?`)) {
      return;
    }

    this.busyId.set(material.id);
    this.error.set(null);
    this.success.set(null);

    this.rawMaterialService.delete(material.id).subscribe({
      next: () => {
        this.success.set(`Raw material '${material.partNumber}' disabled.`);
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
