import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { FeedbackDto, CreateFeedbackInput, UpdateFeedbackInput } from '../models/feedback.model';
import { PagedResult } from '../models/course.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class FeedbackService {
  private base = `${environment.apiUrl}/feedback`;

  constructor(private http: HttpClient) {}

  list(skip = 0, take = 10, sorting?: string, studentName?: string, courseId?: number, minRating?: number, maxRating?: number): Observable<PagedResult<FeedbackDto>> {
    let params = new HttpParams()
      .set('skip', skip)
      .set('take', take);

    if (sorting) params = params.set('sorting', sorting);
    if (studentName) params = params.set('studentName', studentName);
    if (courseId != null) params = params.set('courseId', String(courseId));
    if (typeof minRating === 'number') params = params.set('minRating', String(minRating));
    if (typeof maxRating === 'number') params = params.set('maxRating', String(maxRating));

     // Backend response me data is wrapped in 'result' property
      return this.http.get<any>(this.base, { params }).pipe(
        map(res => res.result)  // Extract the 'result' property
      );
  }

  get(id: number): Observable<FeedbackDto> {
    return this.http.get<FeedbackDto>(`${this.base}/${id}`);
  }

 create(input: CreateFeedbackInput, file?: File): Observable<FeedbackDto> {
  const form = new FormData();
  form.append('studentName', input.studentName);
  form.append('courseId', String(input.courseId));
  form.append('comment', input.comment);
  form.append('rating', String(input.rating));
  if (file) form.append('proof', file, file.name); // <-- use the file parameter
  return this.http.post<FeedbackDto>(this.base, form);
}

update(id: number, input: UpdateFeedbackInput, file?: File): Observable<FeedbackDto> {
  const form = new FormData();
  form.append('studentName', input.studentName);
  form.append('comment', input.comment);
  form.append('rating', String(input.rating));
  if (file) form.append('proof', file, file.name); // <-- use the file parameter
  return this.http.put<FeedbackDto>(`${this.base}/${id}`, form);
}


  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
