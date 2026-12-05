import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AssignMaterialRequest, WipMaterial } from '../models/wip-material.model';
import { Wip, WipRequest } from '../models/wip.model';

@Injectable({ providedIn: 'root' })
export class WipService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${window.API_URL}/api/wip`;

  getAll(includeDisabled = true): Observable<Wip[]> {
    return this.http.get<Wip[]>(this.baseUrl, { params: { includeDisabled } });
  }

  get(id: number): Observable<Wip> {
    return this.http.get<Wip>(`${this.baseUrl}/${id}`);
  }

  create(request: WipRequest): Observable<Wip> {
    return this.http.post<Wip>(this.baseUrl, request);
  }

  update(id: number, request: WipRequest): Observable<Wip> {
    return this.http.put<Wip>(`${this.baseUrl}/${id}`, request);
  }

  setEnabled(id: number, enabled: boolean): Observable<Wip> {
    return this.http.patch<Wip>(`${this.baseUrl}/${id}/enabled`, { enabled });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getMaterials(wipId: number): Observable<WipMaterial[]> {
    return this.http.get<WipMaterial[]>(`${this.baseUrl}/${wipId}/materials`);
  }

  assignMaterial(wipId: number, request: AssignMaterialRequest): Observable<WipMaterial> {
    return this.http.post<WipMaterial>(`${this.baseUrl}/${wipId}/materials`, request);
  }

  removeMaterial(wipId: number, assignmentId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${wipId}/materials/${assignmentId}`);
  }
}
