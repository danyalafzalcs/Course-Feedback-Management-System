import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { FeedbackListComponent } from './feedback-list/feedback-list.component';
import { FeedbackFormComponent } from './feedback-form/feedback-form.component';

const routes: Routes = [
  { path: '', redirectTo: 'list', pathMatch: 'full' }, // Default redirect
  { path: 'list', component: FeedbackListComponent },
  { path: 'create', component: FeedbackFormComponent },
  { path: 'edit/:id', component: FeedbackFormComponent }, // Edit feedback by id
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class FeedbacksRoutingModule {}
