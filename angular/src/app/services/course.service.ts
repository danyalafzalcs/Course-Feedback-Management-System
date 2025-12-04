import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { CourseDto, CreateUpdateCourseDto, PagedResult } from '../models/course.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CourseService {
  private base = `${environment.apiUrl}/course`;

  constructor(private http: HttpClient) {}

 list(skip = 0, take = 10, sorting?: string, search?: string, isActive?: boolean) {
  let params = new HttpParams()
    .set('skip', skip)
    .set('take', take);

  if (sorting) params = params.set('sorting', sorting);
  if (search) params = params.set('search', search);
  if (typeof isActive === 'boolean') params = params.set('isActive', String(isActive));

  // Backend response me data is wrapped in 'result' property
  return this.http.get<any>(this.base, { params }).pipe(
    map(res => res.result)  // Extract the 'result' property
  );
}

  get(id: number): Observable<CourseDto> {
    return this.http.get<CourseDto>(`${this.base}/${id}`);
  }

  create(input: CreateUpdateCourseDto): Observable<CourseDto> {
    return this.http.post<CourseDto>(this.base, input);
  }

  update(id: number, input: CreateUpdateCourseDto): Observable<CourseDto> {
    return this.http.put<CourseDto>(`${this.base}/${id}`, input);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
