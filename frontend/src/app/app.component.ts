import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { BaseChartDirective } from 'ng2-charts';
import { ChartOptions } from 'chart.js';
import { environment } from '../environments/environment';

import {
  Chart as ChartJS,
  Title,
  Tooltip,
  Legend,
  LineElement,
  BarElement,
  PointElement,
  CategoryScale,
  LinearScale,
  LineController,
  BarController
} from 'chart.js';

ChartJS.register(
  Title,
  Tooltip,
  Legend,
  LineController,
  BarController,
  LineElement,
  BarElement,
  PointElement,
  CategoryScale,
  LinearScale
);

interface SimulationRequestDto {
  mortgagePrincipal: number;
  mortgageAprPercent: number;
  mortgageYearsRemaining: number;
  overdraftInitialAdvance: number;
  overdraftAprPercent: number;
  monthlyIncome: number;
  monthlyExpenses: number;
  incomeDay: number;
  expenseDay: number;
  sweepSurplusToMortgage: boolean;
  maxMonths: number;
  monthlySummaryOnly: boolean;
}

interface DailyScheduleEntry {
  date: string;
  mortgagePrincipal: number;
  mortgageInterestAccruedMonth: number;
  overdraftBalance: number;
  overdraftInterestAccrued: number;
  mortgagePayment: number;
  extraSweepToMortgage: number;
  incomeApplied: number;
  expenseApplied: number;
}

interface SimulationResultDto {
  finalMortgagePrincipal: number;
  monthsSimulated: number;
  totalMortgageInterestPaid: number;
  totalOverdraftInterestPaid: number;
  dailySchedule: DailyScheduleEntry[];
  baselineMonths: number;
  monthsSaved: number;
  interestSaved: number;
  netBenefit: number;
  maxOverdraftBalance: number;
}

@Component({
  selector: 'app-root',
  standalone: true,
  template: `
<div class="container">
  <h1>Accelerated Banking Simulator</h1>

  <form (ngSubmit)="run()" class="grid-form">
    <ng-container *ngFor="let field of formFields">
      <label>
        {{field.label}}
        <input
          [type]="field.type"
          [ngModel]="getValue(field.model)"
          (ngModelChange)="setValue(field.model, $event)"
          [name]="field.name"
          [required]="field.required"
          [step]="field.step || 1"
        />
      </label>
    </ng-container>

    <label>
      Sweep Surplus
      <input type="checkbox" [ngModel]="req.sweepSurplusToMortgage" (ngModelChange)="req.sweepSurplusToMortgage = $event" name="sw">
    </label>

    <label>
      Monthly Summary Only
      <input type="checkbox" [ngModel]="req.monthlySummaryOnly" (ngModelChange)="req.monthlySummaryOnly = $event" name="monthlyOnly">
    </label>

    <button type="submit">Run Simulation</button>
  </form>

  <div *ngIf="result" class="result">
    <h2>Summary</h2>
    <p><strong>Final Mortgage Principal:</strong> {{result.finalMortgagePrincipal | number:'1.2-2'}}</p>
    <p><strong>Months Simulated:</strong> {{result.monthsSimulated}}</p>
    <p><strong>Mortgage Interest Accrued:</strong> {{result.totalMortgageInterestPaid | number:'1.2-2'}}</p>
    <p><strong>Overdraft Interest Accrued:</strong> {{result.totalOverdraftInterestPaid | number:'1.2-2'}}</p>

    <h2>Insights</h2>
    <p>Baseline Months: {{ result.baselineMonths }}</p>
    <p>Months Saved: {{ result.monthsSaved }}</p>
    <p>Interest Saved: {{ result.interestSaved | number:'1.2-2' }}</p>
    <p>Net Benefit: {{ result.netBenefit | number:'1.2-2' }}</p>
    <p>Max Overdraft Balance: {{ result.maxOverdraftBalance | number:'1.2-2' }}</p>

    <h3>Chart</h3>
    <div style="display: block;">
<button (click)="toggleChartType()">Toggle Chart Type</button>

<canvas
  baseChart
  [data]="lineChartData"
  [options]="lineChartOptions"
  [type]="lineChartType">
</canvas>

    </div>

    <h3>{{ req.monthlySummaryOnly ? 'Monthly Summary' : 'Daily Analysis' }}</h3>
    <table>
      <thead>
        <tr>
          <th>Date</th><th>Mortgage Principal</th><th>Month Int Bucket</th><th>OD Balance</th>
          <th>OD Interest Δ</th><th>Mortgage Payment</th><th>Sweep</th><th>Income</th><th>Expense</th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let e of result.dailySchedule">
          <td>{{e.date}}</td>
          <td>{{e.mortgagePrincipal | number:'1.2-2'}}</td>
          <td>{{e.mortgageInterestAccruedMonth | number:'1.2-2'}}</td>
          <td>{{e.overdraftBalance | number:'1.2-2'}}</td>
          <td>{{e.overdraftInterestAccrued | number:'1.2-2'}}</td>
          <td>{{e.mortgagePayment | number:'1.2-2'}}</td>
          <td>{{e.extraSweepToMortgage | number:'1.2-2'}}</td>
          <td>{{e.incomeApplied | number:'1.2-2'}}</td>
          <td>{{e.expenseApplied | number:'1.2-2'}}</td>
        </tr>
      </tbody>
    </table>
  </div>
</div>
  `,
  styles: [`
.container {
  max-width: 900px;
  margin: 2rem auto;
  font-family: system-ui, sans-serif;
  background: #fefefe;
  padding: 2rem;
  border-radius: 12px;
  box-shadow: 0 8px 20px rgba(0,0,0,0.1);
}
h1, h2, h3 { color: #1e3a8a; }
.grid-form { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; margin-bottom: 2rem; }
label { display: flex; flex-direction: column; font-weight: 500; font-size: 0.95rem; }
input[type="number"], input[type="checkbox"] { margin-top: 4px; padding: 6px 8px; border-radius: 6px; border: 1px solid #ccc; font-size: 1rem; }
input[type="checkbox"] { width: auto; align-self: start; }
button { grid-column: span 2; padding: 0.7rem 1rem; font-size: 1rem; border: none; border-radius: 8px; background: #1e3a8a; color: white; cursor: pointer; transition: 0.2s; }
button:hover { background: #3b82f6; }
table { width: 100%; border-collapse: collapse; margin-top: 1rem; }
th, td { border: 1px solid #ccc; padding: 6px 8px; text-align: right; }
th { background: #1e3a8a; color: white; }
td:first-child, th:first-child { text-align: left; }
  `],
  imports: [FormsModule, CommonModule, HttpClientModule, BaseChartDirective]
})
export class AppComponent {

  result: SimulationResultDto | null = null;

  req: SimulationRequestDto = {
    mortgagePrincipal: 1_000_000,
    mortgageAprPercent: 6.0,
    mortgageYearsRemaining: 25,
    overdraftInitialAdvance: 50_000,
    overdraftAprPercent: 8.0,
    monthlyIncome: 15_000,
    monthlyExpenses: 8_000,
    incomeDay: 1,
    expenseDay: 20,
    sweepSurplusToMortgage: true,
    maxMonths: 360,
    monthlySummaryOnly: true
  };

  formFields: { label: string; model: keyof SimulationRequestDto; name: string; type: string; step?: number; required: boolean }[] = [
    { label: 'Mortgage Principal', model: 'mortgagePrincipal', name: 'mp', type: 'number', required: true },
    { label: 'Mortgage APR %', model: 'mortgageAprPercent', name: 'ma', type: 'number', step: 0.01, required: true },
    { label: 'Years Remaining', model: 'mortgageYearsRemaining', name: 'yr', type: 'number', required: true },
    { label: 'Overdraft Advance', model: 'overdraftInitialAdvance', name: 'oa', type: 'number', required: true },
    { label: 'Overdraft APR %', model: 'overdraftAprPercent', name: 'oaapr', type: 'number', step: 0.01, required: true },
    { label: 'Monthly Income', model: 'monthlyIncome', name: 'mi', type: 'number', required: true },
    { label: 'Monthly Expenses', model: 'monthlyExpenses', name: 'me', type: 'number', required: true },
    { label: 'Income Day', model: 'incomeDay', name: 'id', type: 'number', required: true },
    { label: 'Expense Day', model: 'expenseDay', name: 'ed', type: 'number', required: true },
    { label: 'Max Months', model: 'maxMonths', name: 'mm', type: 'number', required: true }
  ];

  public lineChartType: 'line' | 'bar' = 'line';

  public lineChartData = {
    labels: ['Jan', 'Feb', 'Mar', 'Apr'],
    datasets: [
      { data: [10, 20, 30, 40], label: 'Mortgage Principal', fill: false, borderColor: 'blue' },
      { data: [5, 15, 25, 35], label: 'Overdraft Balance', fill: false, borderColor: 'red' }
    ]
  };

  public lineChartOptions: ChartOptions<'line' | 'bar'> = {
    responsive: true,
    plugins: {
      legend: {
        position: 'top' as const
      }
    }
  };

  toggleChartType() {
    this.lineChartType = this.lineChartType === 'line' ? 'bar' : 'line';
  }

  constructor(private http: HttpClient) { }

  getValue(key: keyof SimulationRequestDto) {
    return this.req[key];
  }

  setValue(key: keyof SimulationRequestDto, value: any) {
    (this.req as any)[key] = value;
  }

  run() {
    this.http.post<SimulationResultDto>(`${environment.apiUrl}/simulation/run`, this.req)
      .subscribe(r => {
        this.result = r;

        // chart labels
        this.lineChartData.labels = r.dailySchedule.map((e, idx) =>
          this.req.monthlySummaryOnly ? `Month ${idx + 1}` : e.date
        );

        this.lineChartData.datasets[0].data = r.dailySchedule.map(e => e.mortgagePrincipal);
        this.lineChartData.datasets[1].data = r.dailySchedule.map(e => e.overdraftBalance);
      });
  }
}
