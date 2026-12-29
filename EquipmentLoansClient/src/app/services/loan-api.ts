import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api.config';
import { Loan, LoanInput } from '../models/loan';

@Injectable({ providedIn: 'root' })
export class LoanApi {
  private http = inject(HttpClient);
  private url = `${API_URL}/loans`;

  getAll(): Observable<Loan[]> {
    return this.http.get<Loan[]>(this.url);                        // GET api/loans
  }

  create(loan: LoanInput): Observable<Loan> {
    return this.http.post<Loan>(this.url, loan);                   // POST api/loans
  }

  returnLoan(id: number): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}/return`, {});    // PUT api/loans/2/return
  }
}