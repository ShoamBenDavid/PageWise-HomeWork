import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { LoggerService } from './logger.service';

/**
 * Base API Service for HTTP operations
 * Implements common patterns for API calls with logging and error handling
 */
@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private readonly baseUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private logger: LoggerService
  ) {}

  /**
   * GET request with logging
   */
  get<T>(endpoint: string, params?: HttpParams): Observable<T> {
    const url = `${this.baseUrl}/${endpoint}`;
    
    this.logger.log('API GET Request', { url, params: params?.toString() });
    
    return this.http.get<T>(url, { params }).pipe(
      tap(response => this.logger.log('API GET Response', { url, response })),
      catchError(error => this.handleError(error, 'GET', url))
    );
  }

  /**
   * POST request with logging
   */
  post<T>(endpoint: string, body: unknown): Observable<T> {
    const url = `${this.baseUrl}/${endpoint}`;
    
    this.logger.log('API POST Request', { url, body });
    
    return this.http.post<T>(url, body).pipe(
      tap(response => this.logger.log('API POST Response', { url, response })),
      catchError(error => this.handleError(error, 'POST', url))
    );
  }

  /**
   * PUT request with logging
   */
  put<T>(endpoint: string, body: unknown): Observable<T> {
    const url = `${this.baseUrl}/${endpoint}`;
    
    this.logger.log('API PUT Request', { url, body });
    
    return this.http.put<T>(url, body).pipe(
      tap(response => this.logger.log('API PUT Response', { url, response })),
      catchError(error => this.handleError(error, 'PUT', url))
    );
  }

  /**
   * DELETE request with logging
   */
  delete<T>(endpoint: string): Observable<T> {
    const url = `${this.baseUrl}/${endpoint}`;
    
    this.logger.log('API DELETE Request', { url });
    
    return this.http.delete<T>(url).pipe(
      tap(response => this.logger.log('API DELETE Response', { url, response })),
      catchError(error => this.handleError(error, 'DELETE', url))
    );
  }

  /**
   * Centralized error handling
   */
  private handleError(error: HttpErrorResponse, method: string, url: string): Observable<never> {
    let errorMessage = 'An unknown error occurred';
    
    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = `Client Error: ${error.error.message}`;
    } else {
      // Server-side error
      errorMessage = `Server Error: ${error.status} - ${error.message}`;
    }
    
    this.logger.error(`API ${method} Error`, {
      url,
      status: error.status,
      message: errorMessage,
      error: error.error
    });
    
    return throwError(() => new Error(errorMessage));
  }
}

