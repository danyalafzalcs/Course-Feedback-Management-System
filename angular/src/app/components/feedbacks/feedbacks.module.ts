import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FeedbacksRoutingModule } from './feedbacks-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@NgModule({
 
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    FeedbacksRoutingModule
  ]
})
export class FeedbacksModule {}
