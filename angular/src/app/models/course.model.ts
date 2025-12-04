export interface CourseDto {
  id: number; 
  courseName: string;
  instructorName: string;
  isActive: boolean;
}

export interface CreateUpdateCourseDto {
  courseName: string;
  instructorName: string;
  isActive: boolean;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
}
