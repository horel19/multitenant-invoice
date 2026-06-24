import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { InvoiceSummary } from '../models/invoice-summary.model';

@Injectable({
  providedIn: 'root',
})

export class InvoiceService {
  private apiUrl = 'http://localhost:5044/api/timelog';

  constructor( private http: HttpClient) { }

  getBillingSummary(rate: number): Observable<InvoiceSummary> {
    return this.http.get<InvoiceSummary>(`${this.apiUrl}/billing/summary?hourlyRate=${rate}`);
  }

  finalizeBilling(): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/billing/finalize`, {});
  }
}
