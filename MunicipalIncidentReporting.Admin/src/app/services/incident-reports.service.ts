import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
  IncidentReport,
  IncidentReportFilters,
  UpdateIncidentStatusRequest
} from '../models/incident-report.models';

@Injectable({ providedIn: 'root' })
export class IncidentReportsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/reports';

  getReports(filters: IncidentReportFilters): Observable<IncidentReport[]> {
    let params = new HttpParams();

    if (filters.status) {
      params = params.set('status', filters.status);
    }

    if (filters.category) {
      params = params.set('category', filters.category);
    }

    if (filters.dateFrom) {
      params = params.set('dateFrom', filters.dateFrom);
    }

    if (filters.dateTo) {
      params = params.set('dateTo', filters.dateTo);
    }

    if (filters.search) {
      params = params.set('search', filters.search);
    }

    return this.http.get<IncidentReport[]>(this.baseUrl, { params });
  }

  updateStatus(id: number, request: UpdateIncidentStatusRequest): Observable<IncidentReport> {
    return this.http.patch<IncidentReport>(`${this.baseUrl}/${id}/status`, request);
  }
}
