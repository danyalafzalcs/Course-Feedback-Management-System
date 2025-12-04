import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { FeedbackDto, CreateFeedbackInput, UpdateFeedbackInput } from '../../../models/feedback.model';
import { FeedbackService } from '../../../services/feedback.service';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-feedback-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ButtonModule],
  templateUrl: './feedback-form.component.html'
})
export class FeedbackFormComponent implements OnChanges {
  @Input() model: FeedbackDto | null = null;
  @Output() saved = new EventEmitter<FeedbackDto>();
  @Output() cancel = new EventEmitter<void>();

  file?: File;

  // **Fix:** courseId ka initial value null rakha → type number
 form = this.fb.group({
  studentName: ['', [Validators.required, Validators.maxLength(128)]],
  courseId: this.fb.control<number | null>(null, Validators.required), // <number | null> type explicitly
  comment: ['', [Validators.required, Validators.maxLength(500)]],
  rating: [1, [Validators.required, Validators.min(1), Validators.max(5)]]
});


  constructor(private fb: FormBuilder, private service: FeedbackService) {}

  ngOnChanges(changes: SimpleChanges) {
    if (changes['model']) {
      if (this.model) {
        this.form.patchValue({
          studentName: this.model.studentName,
          courseId: this.model.courseId, // number assign directly
          comment: this.model.comment,
          rating: this.model.rating
        });
      } else {
        this.form.reset({ courseId: null, rating: 1 });
      }
    }
  }

  onFileChange(event: any) {
    if (event.target.files && event.target.files.length > 0) {
      this.file = event.target.files[0];
    }
  }

  submit() {
    if (this.form.invalid) return;
    const value = this.form.value as CreateFeedbackInput | UpdateFeedbackInput;

    if (!this.model) {
      this.service.create(value as CreateFeedbackInput, this.file).subscribe(dto => this.saved.emit(dto));
    } else {
      this.service.update(this.model.id, value as UpdateFeedbackInput, this.file).subscribe(dto => this.saved.emit(dto));
    }
  }

  close() {
    this.cancel.emit();
  }
}
