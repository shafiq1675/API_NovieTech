import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@environments/environment';
import { ApiResponse, PageRequest } from '../models/common.model';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  /**
   * GET request
   */
  get<T>(endpoint: string, params?: any): Observable<ApiResponse<T>> {
    let httpParams = new HttpParams();
    
    if (params) {
      Object.keys(params).forEach(key => {
        httpParams = httpParams.set(key, params[key]);
      });
    }

    return this.http.get<ApiResponse<T>>(`${this.apiUrl}${endpoint}`, {
      params: httpParams
    });
  }

  /**
   * POST request
   */
  post<T>(endpoint: string, body: any): Observable<ApiResponse<T>> {
    return this.http.post<ApiResponse<T>>(`${this.apiUrl}${endpoint}`, body);
  }

  /**
   * PUT request
   */
  put<T>(endpoint: string, body: any): Observable<ApiResponse<T>> {
    return this.http.put<ApiResponse<T>>(`${this.apiUrl}${endpoint}`, body);
  }

  /**
   * DELETE request
   */
  delete<T>(endpoint: string): Observable<ApiResponse<T>> {
    return this.http.delete<ApiResponse<T>>(`${this.apiUrl}${endpoint}`);
  }

  /**
   * GET with pagination
   */
  getWithPagination<T>(endpoint: string, pageRequest: PageRequest): Observable<ApiResponse<T[]>> {
    const params = {
      pageNumber: pageRequest.pageNumber.toString(),
      pageSize: pageRequest.pageSize.toString(),
      ...(pageRequest.sortBy && { sortBy: pageRequest.sortBy }),
      ...(pageRequest.sortDirection && { sortDirection: pageRequest.sortDirection })
    };

    return this.get<T[]>(endpoint, params);
  }

  /**
   * Upload file
   */
  uploadFile<T>(endpoint: string, file: File): Observable<ApiResponse<T>> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<ApiResponse<T>>(`${this.apiUrl}${endpoint}`, formData);
  }

  /**
   * Download file
   */
  downloadFile(endpoint: string, filename: string): void {
    this.http.get(`${this.apiUrl}${endpoint}`, { responseType: 'blob' }).subscribe(
      (response: Blob) => {
        const url = window.URL.createObjectURL(response);
        const link = document.createElement('a');
        link.href = url;
        link.download = filename;
        link.click();
        window.URL.revokeObjectURL(url);
      }
    );
  }
}
