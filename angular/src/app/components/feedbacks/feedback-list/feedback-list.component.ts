import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FeedbackDto } from '../../../models/feedback.model';
import { PagedResult } from '../../../models/course.model';
import { FeedbackService } from '../../../services/feedback.service';
import { FeedbackFormComponent } from '../feedback-form/feedback-form.component';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { InputTextModule } from 'primeng/inputtext';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';

@Component({
  selector: 'app-feedback-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    ButtonModule,
    DialogModule,
    ToastModule,
    InputTextModule,
    DropdownModule,
    CalendarModule,
    FeedbackFormComponent
  ],
  templateUrl: './feedback-list.component.html',
  providers: [MessageService]
})
export class FeedbackListComponent implements OnInit {
  feedbacks: FeedbackDto[] = [];
  page = 0;
  pageSize = 10;
  total = 0;
  sorting = 'createdDate DESC';
  search = '';
  courseIdFilter?: number;
  minRating?: number;
  maxRating?: number;
  showForm = false;
  editingFeedback: FeedbackDto | null = null;

  constructor(private service: FeedbackService, private msg: MessageService) {}

  ngOnInit() {
    this.load();
  }

  load() {
    const skip = this.page * this.pageSize;
    this.service
      .list(skip, this.pageSize, this.sorting, this.search || undefined, this.courseIdFilter, this.minRating, this.maxRating)
      .subscribe((res: PagedResult<FeedbackDto>) => {
        this.feedbacks = res.items;
        this.total = res.totalCount;
      });
  }

  // Pagination controls
  next() {
    if ((this.page + 1) * this.pageSize < this.total) {
      this.page++;
      this.load();
    }
  }

  prev() {
    if (this.page > 0) {
      this.page--;
      this.load();
    }
  }

  // CRUD operations
  openCreate() {
    this.editingFeedback = null;
    this.showForm = true;
  }

  openEdit(f: FeedbackDto) {
    this.editingFeedback = f;
    this.showForm = true;
  }

  onSaved() {
    this.showForm = false;
    this.load();
    this.msg.add({ severity: 'success', summary: 'Saved', detail: 'Feedback saved' });
  }

  onCancel() {
    this.showForm = false;
  }

  remove(id: number) {
    this.service.delete(id).subscribe(() => {
      this.load();
      this.msg.add({ severity: 'success', summary: 'Deleted', detail: 'Feedback deleted' });
    });
  }

  // Sorting helper
  sort(field: string, dir: 'ASC' | 'DESC') {
    this.sorting = `${field} ${dir}`;
    this.load();
  }

  // Filters
  applyFilters() {
    this.page = 0; // Reset page when applying new filters
    this.load();
  }
}
