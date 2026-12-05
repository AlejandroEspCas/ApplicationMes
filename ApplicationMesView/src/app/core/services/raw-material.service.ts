import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RawMaterial, RawMaterialRequest } from '../models/raw-material.model';

@Injectable({ providedIn: 'root' })
export class RawMaterialService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${window.API_URL}/api/rawmaterials`;

  getAll(includeDisabled = true): Observable<RawMaterial[]> {
    return this.http.get<RawMaterial[]>(this.baseUrl, { params: { includeDisabled } });
  }

  get(id: number): Observable<RawMaterial> {
    return this.http.get<RawMaterial>(`${this.baseUrl}/${id}`);
  }

  create(request: RawMaterialRequest): Observable<RawMaterial> {
    return this.http.post<RawMaterial>(this.baseUrl, request);
  }

  update(id: number, request: RawMaterialRequest): Observable<RawMaterial> {
    return this.http.put<RawMaterial>(`${this.baseUrl}/${id}`, request);
  }

  setEnabled(id: number, enabled: boolean): Observable<RawMaterial> {
    return this.http.patch<RawMaterial>(`${this.baseUrl}/${id}/enabled`, { enabled });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
