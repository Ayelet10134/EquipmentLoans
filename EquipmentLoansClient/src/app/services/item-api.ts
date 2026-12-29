import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api.config';
import { Item, ItemInput } from '../models/item';

@Injectable({ providedIn: 'root' })
export class ItemApi {
  private http = inject(HttpClient);
  private url = `${API_URL}/items`;

  getAll(): Observable<Item[]> {
    return this.http.get<Item[]>(this.url);                       // GET    api/items
  }

  getById(id: number): Observable<Item> {
    return this.http.get<Item>(`${this.url}/${id}`);              // GET    api/items/3
  }

  create(item: ItemInput): Observable<Item> {
    return this.http.post<Item>(this.url, item);                  // POST   api/items
  }

  update(id: number, item: ItemInput): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, item);        // PUT    api/items/3
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);           // DELETE api/items/3
  }
}