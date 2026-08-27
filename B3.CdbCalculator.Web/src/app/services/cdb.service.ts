import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CdbRequest {
  initialValue: number;
  months: number;
}

export interface CdbResponse {
  grossValue: number;
  netValue: number;
}

@Injectable({
  providedIn: 'root',
})
export class CdbService {
  private readonly apiUrl = 'http://localhost:5164/api/cdb/calculate';

  constructor(private readonly http: HttpClient) {}

  calculateCdb(request: CdbRequest): Observable<CdbResponse> {
    return this.http.post<CdbResponse>(this.apiUrl, request);
  }
}
