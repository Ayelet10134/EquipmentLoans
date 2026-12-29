import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api.config';
import { Category } from '../models/category';

@Injectable({ providedIn: 'root' })
export class CategoryApi {
  private http = inject(HttpClient);

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(`${API_URL}/categories`);   // GET api/categories
  }
}