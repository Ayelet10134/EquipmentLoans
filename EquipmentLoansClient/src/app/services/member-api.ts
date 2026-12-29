import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api.config';
import { Member } from '../models/member';

@Injectable({ providedIn: 'root' })
export class MemberApi {
  private http = inject(HttpClient);

  getAll(): Observable<Member[]> {
    return this.http.get<Member[]>(`${API_URL}/members`);         // GET api/members
  }
}