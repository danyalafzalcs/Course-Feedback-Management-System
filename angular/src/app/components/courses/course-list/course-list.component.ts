import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CourseDto, PagedResult } from '../../../models/course.model';
import { CourseService } from '../../../services/course.service';
import { CourseFormComponent } from '../course-form/course-form.component';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { InputTextModule } from 'primeng/inputtext';
import { DropdownModule } from 'primeng/dropdown';
import {PaginatorModule, } from 'primeng/paginator';

@Component({
  selector: 'app-course-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TableModule, ButtonModule, DialogModule, ToastModule, InputTextModule, DropdownModule, CourseFormComponent, PaginatorModule],
  templateUrl: './course-list.component.html',
  providers: [MessageService]
})
export class CourseListComponent implements OnInit {
  courses: CourseDto[] = [];
  page = 0;
  pageSize = 10;
  total = 0;
  sorting = 'CourseName ASC';
  search = '';
  activeOnly: boolean | null = null;
  showForm = false;
  editingCourse: CourseDto | null = null;
  statusOptions = [
    { label: 'All', value: null },
    { label: 'Active', value: true },
    { label: 'Inactive', value: false }
  ];

  constructor(private service: CourseService, private msg: MessageService) {}

  ngOnInit() { this.load(); }

  load() {
    const skip = this.page * this.pageSize;
    this.service.list(skip, this.pageSize, this.sorting, this.search || undefined, this.activeOnly ?? undefined)
      .subscribe((res: PagedResult<CourseDto>) => {
        
        this.courses = res.items;
        this.total = res.totalCount;
      });
  }

  sort(field: string, dir: 'ASC' | 'DESC') {
    this.sorting = `${field} ${dir}`;
    this.load();
  }

  next() { if ((this.page + 1) * this.pageSize < this.total) { this.page++; this.load(); } }
  prev() { if (this.page > 0) { this.page--; this.load(); } }

  openCreate() { this.editingCourse = null; this.showForm = true; }
  openEdit(course: CourseDto) { this.editingCourse = course; this.showForm = true; }
  onSaved() { this.showForm = false; this.load(); this.msg.add({ severity: 'success', summary: 'Saved', detail: 'Course saved' }); }
  onCancel() { this.showForm = false; }

   remove(id: number) {
    this.service.delete(id).subscribe(() => {
      this.load();
      this.msg.add({ severity: 'success', summary: 'Deleted', detail: 'Course deleted' });
    });
  }

  
  paginate(event: any) {
    this.page = event.page;
    this.pageSize = event.rows;
    this.load();
  }


  
}
