import { Component, ElementRef, OnDestroy, effect, input, viewChild } from '@angular/core';
import {
  Chart,
  registerables,
  type ChartConfiguration,
  type ChartData,
  type ChartOptions,
  type ChartType
} from 'chart.js';

Chart.register(...registerables);

/**
 * Thin Chart.js wrapper. Create the chart once the canvas is available and
 * rebuild it whenever the inputs change; destroy it with the component.
 */
@Component({
  selector: 'app-chart',
  template: '<canvas #canvas role="img" [attr.aria-label]="label()"></canvas>',
  styles: `
    :host {
      display: block;
      position: relative;
      width: 100%;
      height: 100%;
    }
  `
})
export class ChartComponent implements OnDestroy {
  readonly type = input.required<ChartType>();
  readonly data = input.required<ChartData<any>>();
  readonly options = input<ChartOptions<any>>();
  readonly label = input('Chart');

  private readonly canvas = viewChild<ElementRef<HTMLCanvasElement>>('canvas');
  private chart?: Chart;

  constructor() {
    effect(() => {
      const canvas = this.canvas()?.nativeElement;
      const type = this.type();
      const data = this.data();
      const options = this.options();

      if (!canvas) {
        return;
      }

      this.chart?.destroy();
      this.chart = new Chart(canvas, {
        type,
        data,
        options: {
          responsive: true,
          maintainAspectRatio: false,
          ...options
        }
      } as ChartConfiguration);
    });
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }
}
