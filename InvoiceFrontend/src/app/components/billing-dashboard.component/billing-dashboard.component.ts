import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InvoiceService } from '../../services/invoice.service';
import { InvoiceSummary } from '../../models/invoice-summary.model';

@Component({
  selector: 'app-billing-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './billing-dashboard.component.html',
  styleUrl: './billing-dashboard.component.css',
})
export class BillingDashboardComponent implements OnInit {
  summary = signal<InvoiceSummary | null>(null);
  hourlyRate = signal<number>(45);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);
  isLoading = signal<boolean>(false);

  constructor(private invoiceService: InvoiceService) { }

  ngOnInit(): void {
    this.loadBillingData();
  }

  loadBillingData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.invoiceService.getBillingSummary(this.hourlyRate()).subscribe({
      next: (data) => {
        this.summary.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.summary.set(null);
        this.isLoading.set(false);
        
        if (err.status === 404) {
          this.errorMessage.set("No outstanding, un-invoiced records found for this tenant.");
        } else {
          this.errorMessage.set("Could not stablish a connection to the .NET billing backend.");
        }
      }
    });
  }

  onRateChange(): void {
    this.loadBillingData();
    console.log(this.hourlyRate);
  }

  finalizeInvoice(): void {
    if (!confirm("Are you sure you want to finalize these records? This will lock them.")) return;

    this.invoiceService.finalizeBilling().subscribe({
      next: (response) => {
        this.successMessage.set(response.message);
        this.summary.set(null);
        this.hourlyRate.set(45);
        setTimeout(() => this.successMessage.set(null), 5000);
      },
      error: (err) => {
        this.errorMessage.set("An operation error ocurred while finalising the invoice ledger");
      }
    });
  }
}