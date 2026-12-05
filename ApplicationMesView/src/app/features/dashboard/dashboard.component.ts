import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import type { ChartData, ChartOptions } from 'chart.js';
import { catchError, forkJoin, map, of, switchMap } from 'rxjs';
import { extractErrorMessage } from '../../core/http-error';
import { Customer } from '../../core/models/customer.model';
import {
  OPERATION_OPTIONS,
  UNIT_OF_MEASURE_OPTIONS,
  WIP_STATUS_OPTIONS
} from '../../core/models/enums';
import { RawMaterial } from '../../core/models/raw-material.model';
import { WipMaterial } from '../../core/models/wip-material.model';
import { Wip } from '../../core/models/wip.model';
import { CustomerService } from '../../core/services/customer.service';
import { RawMaterialService } from '../../core/services/raw-material.service';
import { WipService } from '../../core/services/wip.service';
import { ChartComponent } from './chart.component';

interface DashboardData {
  customers: Customer[];
  materials: RawMaterial[];
  wips: Wip[];
  assignments: WipMaterial[];
}

@Component({
  selector: 'app-dashboard',
  imports: [ChartComponent, DatePipe, DecimalPipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  private readonly customerService = inject(CustomerService);
  private readonly rawMaterialService = inject(RawMaterialService);
  private readonly wipService = inject(WipService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly lastUpdated = signal<Date | null>(null);
  readonly data = signal<DashboardData | null>(null);

  readonly customers = computed(() => this.data()?.customers ?? []);
  readonly materials = computed(() => this.data()?.materials ?? []);
  readonly wips = computed(() => this.data()?.wips ?? []);
  readonly assignments = computed(() => this.data()?.assignments ?? []);

  readonly customerEnabled = computed(() => this.customers().filter((customer) => customer.enabled).length);
  readonly materialEnabled = computed(
    () => this.materials().filter((material) => material.enabled).length
  );
  readonly wipEnabled = computed(() => this.wips().filter((wip) => wip.enabled).length);
  readonly outOfStock = computed(
    () => this.materials().filter((material) => Number(material.onHandQty) <= 0).length
  );
  readonly quantityConsumed = computed(() =>
    this.assignments().reduce(
      (total, assignment) => total + Number(assignment.quantityUsed),
      0
    )
  );

  readonly lowStockMaterials = computed(() =>
    [...this.materials()]
      .sort((a, b) => Number(a.onHandQty) - Number(b.onHandQty))
      .slice(0, 5)
  );

  readonly statusChartData = computed<ChartData<'doughnut'>>(() => {
    const wips = this.wips();

    return {
      labels: [...WIP_STATUS_OPTIONS],
      datasets: [
        {
          data: WIP_STATUS_OPTIONS.map(
            (status) => wips.filter((wip) => wip.status === status).length
          ),
          backgroundColor: ['#0d6efd', '#ffc107', '#198754'],
          borderWidth: 0
        }
      ]
    };
  });

  readonly uomChartData = computed<ChartData<'pie'>>(() => {
    const materials = this.materials();

    return {
      labels: [...UNIT_OF_MEASURE_OPTIONS],
      datasets: [
        {
          data: UNIT_OF_MEASURE_OPTIONS.map(
            (uom) => materials.filter((material) => material.unitOfMeasure === uom).length
          ),
          backgroundColor: ['#0d6efd', '#20c997', '#fd7e14'],
          borderWidth: 0
        }
      ]
    };
  });

  readonly catalogStatusChartData = computed<ChartData<'bar'>>(() => {
    const enabled = [this.customerEnabled(), this.materialEnabled(), this.wipEnabled()];
    const totals = [this.customers().length, this.materials().length, this.wips().length];

    return {
      labels: ['Customers', 'Raw Materials', 'WIP'],
      datasets: [
        {
          label: 'Enabled',
          data: enabled,
          backgroundColor: '#198754',
          borderRadius: 4,
          maxBarThickness: 36
        },
        {
          label: 'Disabled',
          data: totals.map((total, index) => total - enabled[index]),
          backgroundColor: '#adb5bd',
          borderRadius: 4,
          maxBarThickness: 36
        }
      ]
    };
  });

  readonly activityChartData = computed<ChartData<'line'>>(() => {
    const days = this.lastDays(14);
    const buckets = new Map(days.map((day) => [day.key, 0]));
    const records = [...this.customers(), ...this.materials(), ...this.wips()];

    for (const record of records) {
      const key = this.dateKey(new Date(record.updated));

      if (buckets.has(key)) {
        buckets.set(key, (buckets.get(key) ?? 0) + 1);
      }
    }

    return {
      labels: days.map((day) => day.label),
      datasets: [
        {
          label: 'Records updated',
          data: days.map((day) => buckets.get(day.key) ?? 0),
          borderColor: '#0d6efd',
          backgroundColor: 'rgba(13, 110, 253, 0.12)',
          fill: true,
          tension: 0.35,
          pointRadius: 3,
          pointHoverRadius: 5
        }
      ]
    };
  });

  readonly wipByCustomerChartData = computed<ChartData<'bar'>>(() => {
    const counts = new Map<string, number>();

    for (const wip of this.wips()) {
      const name = wip.customerName || 'Unassigned';
      counts.set(name, (counts.get(name) ?? 0) + 1);
    }

    const sorted = [...counts.entries()].sort((a, b) => b[1] - a[1]).slice(0, 6);

    return {
      labels: sorted.map(([name]) => name),
      datasets: [
        {
          label: 'WIPs',
          data: sorted.map(([, count]) => count),
          backgroundColor: '#0d6efd',
          borderRadius: 5,
          maxBarThickness: 26
        }
      ]
    };
  });

  readonly operationChartData = computed<ChartData<'polarArea'>>(() => {
    const wips = this.wips();

    return {
      labels: [...OPERATION_OPTIONS],
      datasets: [
        {
          data: OPERATION_OPTIONS.map(
            (operation) => wips.filter((wip) => wip.operation === operation).length
          ),
          backgroundColor: [
            'rgba(13, 110, 253, 0.65)',
            'rgba(111, 66, 193, 0.65)',
            'rgba(32, 201, 151, 0.65)'
          ],
          borderWidth: 1
        }
      ]
    };
  });

  readonly doughnutOptions: ChartOptions<'doughnut'> = {
    responsive: true,
    maintainAspectRatio: false,
    cutout: '58%',
    plugins: {
      legend: { position: 'bottom', labels: { boxWidth: 12 } }
    }
  };

  readonly pieOptions: ChartOptions<'pie'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { position: 'bottom', labels: { boxWidth: 12 } }
    }
  };

  readonly stackedBarOptions: ChartOptions<'bar'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { position: 'bottom', labels: { boxWidth: 12 } }
    },
    scales: {
      x: { stacked: true, grid: { display: false } },
      y: { stacked: true, beginAtZero: true, ticks: { precision: 0 } }
    }
  };

  readonly lineOptions: ChartOptions<'line'> = {
    responsive: true,
    maintainAspectRatio: false,
    interaction: { mode: 'index', intersect: false },
    plugins: {
      legend: { display: false }
    },
    scales: {
      x: { grid: { display: false } },
      y: { beginAtZero: true, ticks: { precision: 0 } }
    }
  };

  readonly horizontalBarOptions: ChartOptions<'bar'> = {
    responsive: true,
    maintainAspectRatio: false,
    indexAxis: 'y',
    plugins: {
      legend: { display: false }
    },
    scales: {
      x: { beginAtZero: true, ticks: { precision: 0 } },
      y: { grid: { display: false } }
    }
  };

  readonly polarOptions: ChartOptions<'polarArea'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { position: 'bottom', labels: { boxWidth: 12 } }
    },
    scales: {
      r: { beginAtZero: true, ticks: { precision: 0 } }
    }
  };

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    forkJoin({
      customers: this.customerService.getAll(true),
      materials: this.rawMaterialService.getAll(true),
      wips: this.wipService.getAll(true)
    })
      .pipe(
        switchMap(({ customers, materials, wips }) => {
          const requests = wips.map((wip) =>
            this.wipService
              .getMaterials(wip.id)
              .pipe(catchError(() => of([] as WipMaterial[])))
          );

          const assignments$ = requests.length
            ? forkJoin(requests)
            : of([] as WipMaterial[][]);

          return assignments$.pipe(
            map((lists) => ({
              customers,
              materials,
              wips,
              assignments: lists.flat()
            }))
          );
        })
      )
      .subscribe({
        next: (dashboard) => {
          this.data.set(dashboard);
          this.lastUpdated.set(new Date());
          this.loading.set(false);
        },
        error: (error: unknown) => {
          this.error.set(extractErrorMessage(error));
          this.loading.set(false);
        }
      });
  }

  private lastDays(count: number): { key: string; label: string }[] {
    const days: { key: string; label: string }[] = [];
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    for (let offset = count - 1; offset >= 0; offset--) {
      const date = new Date(today);
      date.setDate(today.getDate() - offset);
      days.push({
        key: this.dateKey(date),
        label: date.toLocaleDateString(undefined, { month: 'short', day: 'numeric' })
      });
    }

    return days;
  }

  private dateKey(date: Date): string {
    const year = date.getFullYear();
    const month = `${date.getMonth() + 1}`.padStart(2, '0');
    const day = `${date.getDate()}`.padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
