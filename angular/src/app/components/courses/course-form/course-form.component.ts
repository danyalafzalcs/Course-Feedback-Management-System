import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { CourseDto, CreateUpdateCourseDto } from '../../../models/course.model';
import { CourseService } from '../../../services/course.service';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-course-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ButtonModule],
  templateUrl: './course-form.component.html'
})
export class CourseFormComponent implements OnChanges {
  @Input() model: CourseDto | null = null;
  @Output() saved = new EventEmitter<CourseDto>();
  @Output() cancel = new EventEmitter<void>();

  form = this.fb.group({
    courseName: ['', [Validators.required, Validators.maxLength(128)]],
    instructorName: ['', [Validators.required, Validators.maxLength(128)]],
    isActive: [true]
  });

  constructor(private fb: FormBuilder, private service: CourseService) {}

  ngOnChanges(changes: SimpleChanges) {
    if (changes['model']) {
      if (this.model) {
        this.form.patchValue({
          courseName: this.model.courseName,
          instructorName: this.model.instructorName,
          isActive: this.model.isActive
        });
      } else {
        this.form.reset({ isActive: true });
      }
    }
  }

  submit() {
    if (this.form.invalid) return;
    const value = this.form.value as CreateUpdateCourseDto;
    if (!this.model) {
      this.service.create(value).subscribe(dto => this.saved.emit(dto));
    } else {
      this.service.update(this.model.id, value).subscribe(dto => this.saved.emit(dto));
    }
  }

  close() { this.cancel.emit(); }
}
