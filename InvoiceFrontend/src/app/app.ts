import { Component } from '@angular/core';
import { BillingDashboardComponent } from './components/billing-dashboard.component/billing-dashboard.component';

@Component({
  selector: 'app-root',
  imports: [BillingDashboardComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
    title = 'InvoiceFrontend';
}