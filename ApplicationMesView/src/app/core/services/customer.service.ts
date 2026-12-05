import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Customer, CustomerRequest } from '../models/customer.model';
declare global {
  interface Window {
    API_URL: string;
  }
}

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${window.API_URL}/api/customers`;

  getAll(includeDisabled = true): Observable<Customer[]> {
    return this.http.get<Customer[]>(this.baseUrl, { params: { includeDisabled } });
  }

  get(id: number): Observable<Customer> {
    return this.http.get<Customer>(`${this.baseUrl}/${id}`);
  }

  create(request: CustomerRequest): Observable<Customer> {
    return this.http.post<Customer>(this.baseUrl, request);
  }

  update(id: number, request: CustomerRequest): Observable<Customer> {
    return this.http.put<Customer>(`${this.baseUrl}/${id}`, request);
  }

  setEnabled(id: number, enabled: boolean): Observable<Customer> {
    return this.http.patch<Customer>(`${this.baseUrl}/${id}/enabled`, { enabled });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
