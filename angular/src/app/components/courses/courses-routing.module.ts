import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CourseListComponent } from './course-list/course-list.component';
import { CourseFormComponent } from './course-form/course-form.component';

const routes: Routes = [
  { path: '', redirectTo: 'list', pathMatch: 'full' }, // Default redirect
  { path: 'list', component: CourseListComponent },
  { path: 'create', component: CourseFormComponent },
  { path: 'edit/:id', component: CourseFormComponent }, // For edit, use id param
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class CoursesRoutingModule {}
