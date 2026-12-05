import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { extractErrorMessage } from '../../core/http-error';
import { Wip } from '../../core/models/wip.model';
import { WipService } from '../../core/services/wip.service';

@Component({
  selector: 'app-wip-list',
  imports: [RouterLink, DatePipe],
  templateUrl: './wip-list.component.html'
})
export class WipListComponent implements OnInit {
  private readonly wipService = inject(WipService);

  readonly wips = signal<Wip[]>([]);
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

    this.wipService.getAll(true).subscribe({
      next: (wips) => {
        this.wips.set(wips);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.loading.set(false);
      }
    });
  }

  toggleEnabled(wip: Wip): void {
    this.busyId.set(wip.id);
    this.error.set(null);
    this.success.set(null);

    this.wipService.setEnabled(wip.id, !wip.enabled).subscribe({
      next: (updated) => {
        this.wips.update((list) => list.map((item) => (item.id === updated.id ? updated : item)));
        this.success.set(`WIP '${updated.serialNumber}' ${updated.enabled ? 'enabled' : 'disabled'}.`);
        this.busyId.set(null);
      },
      error: (error: unknown) => {
        this.error.set(extractErrorMessage(error));
        this.busyId.set(null);
      }
    });
  }

  remove(wip: Wip): void {
    if (!window.confirm(`Disable WIP '${wip.serialNumber}'?`)) {
      return;
    }

    this.busyId.set(wip.id);
    this.error.set(null);
    this.success.set(null);

    this.wipService.delete(wip.id).subscribe({
      next: () => {
        this.success.set(`WIP '${wip.serialNumber}' disabled.`);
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
